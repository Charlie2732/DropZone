# Contract: Core (feature 008 additions)

Earlier core contracts (C1–C48) still hold.

```csharp
namespace DropZone.Core.Presentation;

public readonly record struct BrowserDisplay(bool CanFullscreen, bool IsIPhone, bool FromHomeScreen);

public enum FullscreenOffer { None, Toggle, HomeScreenHelp }

public static class FullscreenOffers
{
    public static FullscreenOffer For(BrowserDisplay display);
}

namespace DropZone.Core.Input;

public static class FullscreenKey
{
    public static bool IsToggle(string key, bool repeat, bool ctrl, bool alt, bool meta);
}

namespace DropZone.Core;

public sealed class GameSession
{
    public bool HelpOpen { get; }
    public IReadOnlyList<AudioCommand> OpenHelp();
    public IReadOnlyList<AudioCommand> CloseHelp();
    // existing members unchanged
}
```

| Id | Guarantee |
|----|-----------|
| C49 | `For` follows the order in [data-model.md](../data-model.md#fullscreenoffer) for all eight combinations. |
| C50 | `IsToggle` is true only for `"f"` or `"F"` with `repeat`, `ctrl`, `alt` and `meta` all false. |
| C51 | `OpenHelp` on a running game pauses it and returns the pause commands; `CloseHelp` then resumes it from the same state and returns the resume commands. |
| C52 | A game paused before `OpenHelp` is still paused after `CloseHelp`. On the title screen and at game over only `HelpOpen` changes. On the splash `OpenHelp` does nothing. Opening twice or closing when closed does nothing. |
| C53 | While `HelpOpen`, `Start`, `Restart`, `TogglePause` and `PressStart` change nothing and return no commands. `ToggleMute` still works, and muting then closing keeps the new setting. |
| C54 | The repository holds: a manifest with name and short name "DropZone", `display` "standalone", relative `start_url`, `scope` and icon paths, palette colors, and icons of 192 and 512; PNG icons of 180, 192 and 512 that match their size, are fully opaque and use only palette colors; and in `index.html` the manifest link and the tags of research R6. |
