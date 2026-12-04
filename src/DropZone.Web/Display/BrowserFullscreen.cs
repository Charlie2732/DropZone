using DropZone.Core.Presentation;
using Microsoft.JSInterop;

namespace DropZone.Web.Display;

/// <summary>
/// Thin wrapper over <c>wwwroot/js/fullscreen.js</c> (feature 008, contracts/ui.md). It holds no rules:
/// <see cref="FullscreenOffers"/> decides what the button does. Errors never reach the player.
/// </summary>
public sealed class BrowserFullscreen(IJSRuntime js) : IAsyncDisposable
{
    private IJSInProcessObjectReference? _module;
    private DotNetObjectReference<BrowserFullscreen>? _self;

    /// <summary><see cref="FullscreenOffer.None"/> until the browser has answered, and if the module fails.</summary>
    public FullscreenOffer Offer { get; private set; } = FullscreenOffer.None;

    /// <summary>Set only from what the browser reports.</summary>
    public bool IsFullscreen { get; private set; }

    /// <summary>Raised when <see cref="IsFullscreen"/> changed.</summary>
    public event Action? Changed;

    public async Task InitAsync()
    {
        try
        {
            _module ??= await js.InvokeAsync<IJSInProcessObjectReference>("import", "./js/fullscreen.js");
            _self ??= DotNetObjectReference.Create(this);
            var found = _module.Invoke<Found>("init", _self);
            IsFullscreen = found.IsFullscreen;
            Offer = FullscreenOffers.For(new BrowserDisplay(found.CanFullscreen, found.IsIPhone, found.FromHomeScreen));
        }
        catch (JSException)
        {
            Offer = FullscreenOffer.None;
        }
    }

    /// <summary>
    /// Enters or leaves fullscreen. Synchronous: browsers only allow it while handling the player's action.
    /// </summary>
    public void Toggle()
    {
        try
        {
            _module?.InvokeVoid("toggle");
        }
        catch (JSException)
        {
            // The game goes on as it was.
        }
    }

    [JSInvokable]
    public void OnFullscreenChanged(bool isFullscreen)
    {
        if (isFullscreen == IsFullscreen)
        {
            return;
        }

        IsFullscreen = isFullscreen;
        Changed?.Invoke();
    }

    public async ValueTask DisposeAsync()
    {
        if (_module is not null)
        {
            try
            {
                _module.InvokeVoid("dispose");
                await _module.DisposeAsync();
            }
            catch (Exception e) when (e is JSException or JSDisconnectedException)
            {
                // The page is already gone.
            }
        }

        _self?.Dispose();
    }

    private sealed record Found(bool CanFullscreen, bool IsIPhone, bool FromHomeScreen, bool IsFullscreen);
}
