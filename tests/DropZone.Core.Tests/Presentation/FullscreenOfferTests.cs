using DropZone.Core.Presentation;

namespace DropZone.Core.Tests.Presentation;

/// <summary>Contract C49: what the fullscreen button does in a given browser (feature 008).</summary>
public class FullscreenOfferTests
{
    [Theory]
    // can fullscreen, iPhone, from home screen
    [InlineData(false, false, false, FullscreenOffer.None)]
    [InlineData(false, false, true, FullscreenOffer.None)]
    [InlineData(false, true, false, FullscreenOffer.HomeScreenHelp)]
    [InlineData(false, true, true, FullscreenOffer.None)]
    [InlineData(true, false, false, FullscreenOffer.Toggle)]
    [InlineData(true, false, true, FullscreenOffer.None)]
    [InlineData(true, true, false, FullscreenOffer.Toggle)]
    [InlineData(true, true, true, FullscreenOffer.None)]
    public void C49_the_offer_follows_the_browser(bool canFullscreen, bool isIPhone, bool fromHomeScreen, FullscreenOffer expected)
    {
        Assert.Equal(expected, FullscreenOffers.For(new BrowserDisplay(canFullscreen, isIPhone, fromHomeScreen)));
    }
}
