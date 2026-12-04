namespace DropZone.Core.Presentation;

/// <summary>What the page found out about the browser (feature 008, data-model.md BrowserDisplay).</summary>
/// <param name="CanFullscreen">The page can be made fullscreen.</param>
/// <param name="IsIPhone">iPhone or iPod.</param>
/// <param name="FromHomeScreen">Opened as a home screen app, so there are no browser bars to hide.</param>
public readonly record struct BrowserDisplay(bool CanFullscreen, bool IsIPhone, bool FromHomeScreen);

/// <summary>What the fullscreen button does (data-model.md FullscreenOffer).</summary>
public enum FullscreenOffer
{
    /// <summary>No button.</summary>
    None,

    /// <summary>Enters and leaves fullscreen.</summary>
    Toggle,

    /// <summary>Explains how to add the game to the home screen.</summary>
    HomeScreenHelp,
}

/// <summary>Contract C49 (research.md R2).</summary>
public static class FullscreenOffers
{
    public static FullscreenOffer For(BrowserDisplay display)
    {
        if (display.FromHomeScreen)
        {
            return FullscreenOffer.None;
        }

        if (display.CanFullscreen)
        {
            return FullscreenOffer.Toggle;
        }

        return display.IsIPhone ? FullscreenOffer.HomeScreenHelp : FullscreenOffer.None;
    }
}
