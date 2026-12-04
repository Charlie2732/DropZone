namespace DropZone.Core.Input;

/// <summary>Which key press means fullscreen (feature 008, research.md R3). Esc is the browser's own.</summary>
public static class FullscreenKey
{
    /// <summary>Contract C50: F on its own; not a held repeat and not a shortcut such as Ctrl+F.</summary>
    public static bool IsToggle(string key, bool repeat, bool ctrl, bool alt, bool meta) =>
        key is "f" or "F" && !repeat && !ctrl && !alt && !meta;
}
