// DropZone zoom and scroll guard for touch screens (specs/005-mobile/research.md R5, owner-approved).
// CSS asks the browser not to zoom or scroll; iOS Safari does not always listen. This module cancels the
// browser's own gestures. It holds no game rules, and the guard does nothing unless the main pointer is
// touch. Pointer events, which the game's gestures use, still arrive. iOS system gestures from the screen
// edges cannot be blocked by a page. For the gestures it also answers what the screen is like (feature 009,
// research.md R3, owner-approved).

const touchScreen = window.matchMedia("(pointer: coarse)");
const DOUBLE_TAP_MS = 300;
let lastTapEnd = -Infinity;

function guard(type, handle) {
    document.addEventListener(type, event => {
        if (touchScreen.matches && event.cancelable) {
            handle(event);
        }
    }, { passive: false });
}

const cancel = event => event.preventDefault();
const closest = (event, selector) => event.target instanceof Element ? event.target.closest(selector) : null;

// Pinch (Safari's own gesture events).
guard("gesturestart", cancel);
guard("gesturechange", cancel);
guard("gestureend", cancel);

// Scrolling, rubber banding and pinch.
guard("touchmove", cancel);

// Double-tap zoom and long press on the game. Buttons need their click, so they are left alone.
guard("touchstart", event => {
    if (closest(event, "[data-touch-surface]") && !closest(event, "button")) {
        event.preventDefault();
    }
});

// Double-tap zoom elsewhere, such as on the splash and title screens.
guard("touchend", event => {
    if (closest(event, "button")) {
        return;
    }

    if (event.timeStamp - lastTapEnd < DOUBLE_TAP_MS) {
        event.preventDefault();
    }

    lastTapEnd = event.timeStamp;
});

guard("dblclick", cancel);

/** Whether the phone layout is shown, and how wide a play area cell is now (0 without a play area). */
export function readScreen() {
    const cell = document.querySelector('[data-testid="cell"]');
    return {
        phone: window.matchMedia("(pointer: coarse) and (orientation: portrait)").matches,
        cellWidth: cell ? cell.getBoundingClientRect().width : 0,
    };
}

// The one thing DropZone stores on the device: that the gesture panel has been closed (009 data-model.md).
const GUIDE_SEEN = "dropzone.gestures-seen";

/** False also when the browser will not say, for example in some private windows. */
export function guideSeen() {
    try {
        return window.localStorage.getItem(GUIDE_SEEN) === "1";
    } catch {
        return false;
    }
}

export function rememberGuide() {
    try {
        window.localStorage.setItem(GUIDE_SEEN, "1");
    } catch {
        // The panel is then shown again on the next visit.
    }
}
