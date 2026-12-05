using DropZone.Core.Audio;

namespace DropZone.Core.Presentation;

/// <summary>Contract C71 (feature 011): the colors a level has. They change when the song changes.</summary>
public static class LevelTheme
{
    /// <returns>1 (blue), 2 (violet) or 3 (red).</returns>
    public static int For(int level) => Song.TrackForLevel(level) + 1;
}
