// DropZone fullscreen (specs/008-fullscreen/research.md R1 and R2, owner-approved 2026-12-04). Blazor has no
// way to reach the browser's fullscreen, so this module reports what the browser can do, toggles it and tells
// the page when it changes. It holds no game rules: what to show is decided in DropZone.Core.

const root = document.documentElement;
const changeEvents = ["fullscreenchange", "webkitfullscreenchange"];
let report = null;

const isFullscreen = () => !!(document.fullscreenElement || document.webkitFullscreenElement);

export function init(listener) {
    dispose();
    report = () => listener.invokeMethodAsync("OnFullscreenChanged", isFullscreen()).catch(() => { });
    changeEvents.forEach(type => document.addEventListener(type, report));

    return {
        canFullscreen: !!(document.fullscreenEnabled || document.webkitFullscreenEnabled),
        isIPhone: /iPhone|iPod/.test(navigator.userAgent),
        // Not (display-mode: fullscreen): that also matches during ordinary fullscreen.
        fromHomeScreen: window.matchMedia("(display-mode: standalone)").matches || navigator.standalone === true,
        isFullscreen: isFullscreen(),
    };
}

// Called straight from the player's click or key press, so the request must not wait for anything. A refusal
// changes nothing: the page only believes the change events.
export function toggle() {
    try {
        const request = isFullscreen()
            ? (document.exitFullscreen || document.webkitExitFullscreen).call(document)
            : (root.requestFullscreen || root.webkitRequestFullscreen).call(root);
        request?.catch(() => { });
    } catch {
        // Not possible here; the game goes on as it was.
    }
}

export function dispose() {
    if (report) {
        changeEvents.forEach(type => document.removeEventListener(type, report));
        report = null;
    }
}
