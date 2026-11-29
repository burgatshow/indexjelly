using System;
using System.Collections.Generic;

namespace Jellyfin.Plugin.IndexJelly.Services;

/// <summary>The scheduled tasks that take part in indexing.</summary>
internal static class IndexingTasks
{
    /// <summary>Scheduled task keys that take part in indexing.</summary>
    public static readonly HashSet<string> Keys = new(StringComparer.OrdinalIgnoreCase)
    {
        "RefreshLibrary",
        "RefreshTrickplayImages",
        "RefreshChapterImages",
        "ExtractKeyframes",
        "KeyframeExtraction",
        "RefreshPeople",
        "MediaSegmentExtract",
        "AudioNormalization",
        "RefreshMediaSegments"
    };

    /// <summary>Whether a task is shown and recorded: an indexing task, or any task of the Library category.</summary>
    public static bool Relevant(string? key, string? category)
    {
        return (key is not null && Keys.Contains(key)) || string.Equals(category, "Library", StringComparison.OrdinalIgnoreCase);
    }
}
