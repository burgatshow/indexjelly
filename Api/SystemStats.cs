using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Jellyfin.Plugin.IndexJelly.Api;

/// <summary>
/// Server load from the Linux <c>/proc</c> file system (taken over from StreamJelly): CPU and memory of the machine, and the CPU and
/// memory of single processes (the ffmpeg / ffprobe jobs of indexing). CPU usage is a rate, so it is measured between two
/// calls: the first call after start (or after a long pause) has no CPU value yet.
/// On other operating systems everything is null.
/// </summary>
internal static class SystemStats
{
    /// <summary>Clock ticks per second of the /proc counters (USER_HZ); 100 on every common Linux build.</summary>
    private const double ClockTicks = 100d;

    private static readonly TimeSpan MaxSampleAge = TimeSpan.FromMinutes(2);
    private static readonly object Lock = new();
    private static readonly Dictionary<int, (long Ticks, DateTime At)> ProcessSamples = new();
    private static (long Total, long Idle, DateTime At)? _lastCpu;

    /// <summary>Gets the load of the whole machine.</summary>
    /// <returns>The load, or null when /proc is not available.</returns>
    public static SystemLoadInfo? ReadSystem()
    {
        if (!OperatingSystem.IsLinux() || !File.Exists("/proc/stat"))
        {
            return null;
        }

        var info = new SystemLoadInfo { Cores = Environment.ProcessorCount };
        try
        {
            // cpu  user nice system idle iowait irq softirq steal ...
            var line = File.ReadLines("/proc/stat").FirstOrDefault(l => l.StartsWith("cpu ", StringComparison.Ordinal));
            if (line is not null)
            {
                var values = line.Split(' ', StringSplitOptions.RemoveEmptyEntries).Skip(1).Take(8)
                    .Select(v => long.Parse(v, CultureInfo.InvariantCulture)).ToArray();
                if (values.Length >= 5)
                {
                    var total = values.Sum();
                    var idle = values[3] + values[4];
                    var now = DateTime.UtcNow;
                    lock (Lock)
                    {
                        if (_lastCpu is { } last && now - last.At < MaxSampleAge && total > last.Total)
                        {
                            var busy = (total - last.Total) - (idle - last.Idle);
                            info.CpuPercent = Math.Round(Math.Clamp(100d * busy / (total - last.Total), 0, 100), 1);
                        }

                        _lastCpu = (total, idle, now);
                    }
                }
            }

            var mem = ReadKeyValues("/proc/meminfo");
            if (mem.TryGetValue("MemTotal", out var memTotal))
            {
                info.MemoryTotalBytes = memTotal * 1024;
                if (mem.TryGetValue("MemAvailable", out var memAvailable))
                {
                    info.MemoryUsedBytes = (memTotal - memAvailable) * 1024;
                }
            }

            var load = File.ReadAllText("/proc/loadavg").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (load.Length > 0 && double.TryParse(load[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var load1))
            {
                info.LoadAverage = load1;
            }
        }
        catch (Exception)
        {
            // Best effort: whatever could be read is returned.
        }

        return info;
    }

    /// <summary>Gets the CPU share (of the whole machine, in percent) and the resident memory of a process.</summary>
    /// <param name="pid">The process id.</param>
    /// <param name="cpuPercent">The CPU share since the previous call for this process; null on the first call.</param>
    /// <param name="memoryBytes">The resident memory.</param>
    public static void ReadProcess(int pid, out double? cpuPercent, out long? memoryBytes)
    {
        cpuPercent = null;
        memoryBytes = null;
        if (!OperatingSystem.IsLinux())
        {
            return;
        }

        try
        {
            // The command name (2nd field) is in parentheses and may contain spaces: count from after it.
            var stat = File.ReadAllText($"/proc/{pid}/stat");
            var fields = stat[(stat.LastIndexOf(')') + 2)..].Split(' ', StringSplitOptions.RemoveEmptyEntries);

            // fields[0] is the 3rd field (state); utime and stime are the 14th and 15th fields.
            var ticks = long.Parse(fields[11], CultureInfo.InvariantCulture) + long.Parse(fields[12], CultureInfo.InvariantCulture);
            var now = DateTime.UtcNow;
            lock (Lock)
            {
                if (ProcessSamples.TryGetValue(pid, out var last) && now - last.At < MaxSampleAge && ticks >= last.Ticks)
                {
                    var seconds = (now - last.At).TotalSeconds;
                    if (seconds > 0.2)
                    {
                        var cores = Math.Max(1, Environment.ProcessorCount);
                        cpuPercent = Math.Round(Math.Clamp(100d * (ticks - last.Ticks) / ClockTicks / seconds / cores, 0, 100), 1);
                    }
                }

                ProcessSamples[pid] = (ticks, now);

                // Forget processes that have not been asked about for a while.
                foreach (var old in ProcessSamples.Where(p => now - p.Value.At > MaxSampleAge).Select(p => p.Key).ToList())
                {
                    ProcessSamples.Remove(old);
                }
            }

            var status = ReadKeyValues($"/proc/{pid}/status");
            if (status.TryGetValue("VmRSS", out var rss))
            {
                memoryBytes = rss * 1024;
            }
        }
        catch (Exception)
        {
            // The process may have ended in the meantime.
        }
    }

    /// <summary>Reads "Key:   1234 kB" lines; the values are returned as numbers (kB where the file says kB).</summary>
    private static Dictionary<string, long> ReadKeyValues(string path)
    {
        var result = new Dictionary<string, long>(StringComparer.Ordinal);
        foreach (var line in File.ReadLines(path))
        {
            var colon = line.IndexOf(':', StringComparison.Ordinal);
            if (colon <= 0)
            {
                continue;
            }

            var value = line[(colon + 1)..].Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
            if (value is not null && long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number))
            {
                result[line[..colon]] = number;
            }
        }

        return result;
    }
}
