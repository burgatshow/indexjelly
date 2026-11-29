using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jellyfin.Plugin.IndexJelly.Api;
using MediaBrowser.Common.Configuration;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.IndexJelly.Services;

/// <summary>
/// The statistics, in Jellyfin's data folder (<c>data/indexjelly</c>):
/// <c>daily.json</c> holds the state of every library once a day (the last count of the day), and
/// <c>tasks.jsonl</c> one line per finished indexing or library task. Old entries are dropped by the
/// retention setting.
/// </summary>
public class StatsStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = false
    };

    /// <summary>During busy indexing the count runs every minute; today's entry is written at most this often.</summary>
    private static readonly TimeSpan MinDailyWriteInterval = TimeSpan.FromMinutes(10);

    private readonly object _lock = new();
    private readonly string _dailyPath;
    private readonly string _tasksPath;
    private readonly ILogger<StatsStore> _logger;
    private List<DailyRecord>? _daily;
    private DateTime _lastDailyWrite = DateTime.MinValue;
    private DateTime _lastTaskPrune = DateTime.MinValue;

    public StatsStore(IApplicationPaths paths, ILogger<StatsStore> logger)
    {
        _logger = logger;
        var dir = Path.Combine(paths.DataPath, "indexjelly");
        try
        {
            Directory.CreateDirectory(dir);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "IndexJelly: could not create the statistics folder {Dir}", dir);
        }

        _dailyPath = Path.Combine(dir, "daily.json");
        _tasksPath = Path.Combine(dir, "tasks.jsonl");
    }

    /// <summary>Gets the retention in days from the settings; 0 keeps everything.</summary>
    private static int KeepDays => Math.Max(0, Plugin.Instance?.Configuration.StatsDays ?? 365);

    /// <summary>The server's local date, which is what "a day" means on the statistics page.</summary>
    public static string DayOf(DateTime utc) => (utc.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(utc, DateTimeKind.Utc) : utc).ToLocalTime().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>Stores a finished count as today's state (replacing an earlier count of today).</summary>
    public void RecordDaily(DailyRecord record)
    {
        lock (_lock)
        {
            var list = LoadDailyLocked();
            var existing = list.FindIndex(r => r.Date == record.Date);
            var isNewDay = existing < 0;
            if (isNewDay)
            {
                list.Add(record);
            }
            else
            {
                list[existing] = record;
            }

            // a new day is written at once; within the day the file is refreshed every few minutes
            if (!isNewDay && DateTime.UtcNow - _lastDailyWrite < MinDailyWriteInterval)
            {
                return;
            }

            var keep = KeepDays;
            if (keep > 0)
            {
                var from = DayOf(DateTime.UtcNow.AddDays(-keep));
                list.RemoveAll(r => string.CompareOrdinal(r.Date, from) < 0);
            }

            list.Sort((a, b) => string.CompareOrdinal(a.Date, b.Date));
            WriteAtomic(_dailyPath, JsonSerializer.Serialize(list, JsonOptions));
            _lastDailyWrite = DateTime.UtcNow;
        }
    }

    /// <summary>Appends a finished task run.</summary>
    public void RecordTask(TaskRunRecord record)
    {
        lock (_lock)
        {
            try
            {
                File.AppendAllText(_tasksPath, JsonSerializer.Serialize(record, JsonOptions) + "\n");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "IndexJelly: could not write the task statistics");
            }

            if (DateTime.UtcNow - _lastTaskPrune > TimeSpan.FromHours(6))
            {
                PruneTasksLocked();
            }
        }
    }

    /// <summary>The daily states of the last <paramref name="days"/> days (0: all), oldest first.</summary>
    public List<DailyRecord> ReadDaily(int days)
    {
        lock (_lock)
        {
            var list = LoadDailyLocked();
            if (days <= 0)
            {
                return list.ToList();
            }

            var from = DayOf(DateTime.UtcNow.AddDays(-(days - 1)));
            return list.Where(r => string.CompareOrdinal(r.Date, from) >= 0).ToList();
        }
    }

    /// <summary>The task runs that ended within the last <paramref name="days"/> days (0: all), newest first.</summary>
    public List<TaskRunRecord> ReadTasks(int days)
    {
        var from = days > 0 ? DateTime.UtcNow.AddDays(-days) : DateTime.MinValue;
        lock (_lock)
        {
            return ReadTasksLocked().Where(r => r.EndUtc >= from).OrderByDescending(r => r.EndUtc).ToList();
        }
    }

    /// <summary>Deletes all statistics.</summary>
    public void Clear()
    {
        lock (_lock)
        {
            foreach (var path in new[] { _dailyPath, _tasksPath })
            {
                try
                {
                    File.Delete(path);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "IndexJelly: could not delete {Path}", path);
                }
            }

            _daily = new List<DailyRecord>();
        }
    }

    private List<DailyRecord> LoadDailyLocked()
    {
        if (_daily is not null)
        {
            return _daily;
        }

        _daily = new List<DailyRecord>();
        try
        {
            if (File.Exists(_dailyPath))
            {
                _daily = JsonSerializer.Deserialize<List<DailyRecord>>(File.ReadAllText(_dailyPath), JsonOptions) ?? new List<DailyRecord>();
            }
        }
        catch (Exception ex)
        {
            // a damaged file (e.g. power loss while writing) starts the statistics again instead of failing
            _logger.LogWarning(ex, "IndexJelly: could not read {Path}, starting it again", _dailyPath);
        }

        return _daily;
    }

    private void PruneTasksLocked()
    {
        _lastTaskPrune = DateTime.UtcNow;
        var keep = KeepDays;
        if (keep <= 0 || !File.Exists(_tasksPath))
        {
            return;
        }

        try
        {
            var from = DateTime.UtcNow.AddDays(-keep);
            var all = ReadTasksLocked();
            var kept = all.Where(r => r.EndUtc >= from).ToList();
            if (kept.Count != all.Count)
            {
                WriteAtomic(_tasksPath, string.Join("\n", kept.Select(r => JsonSerializer.Serialize(r, JsonOptions))) + "\n");
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "IndexJelly: could not prune the task statistics");
        }
    }

    private List<TaskRunRecord> ReadTasksLocked()
    {
        var list = new List<TaskRunRecord>();
        if (!File.Exists(_tasksPath))
        {
            return list;
        }

        try
        {
            foreach (var line in File.ReadLines(_tasksPath))
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                try
                {
                    var record = JsonSerializer.Deserialize<TaskRunRecord>(line, JsonOptions);
                    if (record is not null)
                    {
                        list.Add(record);
                    }
                }
                catch (JsonException)
                {
                    // a damaged line is skipped
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "IndexJelly: could not read the task statistics");
        }

        return list;
    }

    private void WriteAtomic(string path, string content)
    {
        try
        {
            var tmp = path + ".tmp";
            File.WriteAllText(tmp, content);
            File.Move(tmp, path, true);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "IndexJelly: could not write {Path}", path);
        }
    }
}
