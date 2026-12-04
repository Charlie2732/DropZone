using Microsoft.JSInterop;

namespace DropZone.Web.Display;

/// <summary>
/// Thin wrapper over <c>wwwroot/js/touch.js</c> (feature 009, contracts/ui.md "Page module"). It holds no rules.
/// Errors never reach the player: without the module the screen counts as not a phone's.
/// </summary>
public sealed class BrowserTouch(IJSRuntime js) : IAsyncDisposable
{
    private IJSInProcessObjectReference? _module;

    /// <summary>Closed during this visit, whether or not the browser could store that.</summary>
    private bool _guideClosed;

    public async Task InitAsync()
    {
        try
        {
            _module ??= await js.InvokeAsync<IJSInProcessObjectReference>("import", "./js/touch.js");
        }
        catch (JSException)
        {
            // The game stays playable; gestures use their default cell width.
        }
    }

    public ScreenReading ReadScreen()
    {
        try
        {
            return _module?.Invoke<ScreenReading>("readScreen") ?? default;
        }
        catch (JSException)
        {
            return default;
        }
    }

    /// <summary>The phone layout is shown to someone who has not closed the gesture panel before.</summary>
    public bool ShouldShowGuide()
    {
        try
        {
            return !_guideClosed && ReadScreen().Phone && _module?.Invoke<bool>("guideSeen") == false;
        }
        catch (JSException)
        {
            return false;
        }
    }

    public void RememberGuide()
    {
        _guideClosed = true;
        try
        {
            _module?.InvokeVoid("rememberGuide");
        }
        catch (JSException)
        {
            // Remembered for this visit only.
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_module is not null)
        {
            try
            {
                await _module.DisposeAsync();
            }
            catch (Exception e) when (e is JSException or JSDisconnectedException)
            {
                // The page is already gone.
            }
        }
    }
}

/// <param name="Phone">The phone layout is shown.</param>
/// <param name="CellWidth">A play area cell on screen in CSS pixels; 0 without a play area.</param>
public readonly record struct ScreenReading(bool Phone, double CellWidth);
