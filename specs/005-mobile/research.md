# Research: Mobile Play in Portrait

## R1 — Touch input through Blazor pointer events

- **Decision**: Blazor pointer events on elements with `touch-action: none`. The directional pad
  is one element of fixed size; its children have `pointer-events: none`, so `OffsetX`/`OffsetY`
  are relative to the pad, and Core maps them to a direction. `pointerdown` uses
  `preventDefault`, and the controls are not focusable elements.
- **Rationale**: A touch pointer is captured by the element it started on, so `pointerenter` and
  `pointerleave` do not report sliding (FR-012); coordinates do. A fixed size means Core knows
  the geometry without measuring the DOM. Keeping focus on the game container matters because
  its `focusout` releases all held input, which would drop a held direction when A is tapped.
- **Alternatives**: A new `touch.js` module with `elementFromPoint` (needs approval, Constitution
  IV, and puts input mapping outside tests). One button element per direction (no sliding).

## R2 — Choosing the touch layout

- **Decision**: CSS media query `(pointer: coarse) and (orientation: portrait)`. The controller
  is always in the markup and hidden otherwise. Page behavior rules (R5) use `(pointer: coarse)`.
- **Rationale**: `pointer` describes the main pointer, which is the spec's definition. A laptop
  with mouse and touch screen reports `fine`. No detection code, and rotation switches layout by
  itself without touching game state. In landscape the desktop layout is shown.
- **Alternatives**: User-agent sniffing or screen width (wrong on tablets and small windows).

## R3 — Several fingers

- **Decision**: `TouchController` keeps the button of each active pointer id. A direction or soft
  drop is pressed when a pointer enters it and released when the last pointer on it leaves or
  lifts. A new direction replaces the held one; lifting the replaced one does nothing, and
  lifting the new one does not bring the old one back. A, START and SELECT act once, on touch.
- **Rationale**: Same behavior as the arrow keys. Acting on `pointerdown` meets FR-013, and a
  touch that began before game over cannot act again afterwards.
- A pointer that stays on its button after pause, lock or a new game does not press it again,
  matching a held key.
- `pointerup`, `pointercancel` and `lostpointercapture` all end a pointer. The game loop's gap
  check (tab hidden) also releases all touches, in case the browser reports none of them.

## R4 — Sizes and sharp pixels

- **Decision**: Controller height `min(25dvh, 140px + bottom safe area)`; the pad touch area is
  a fixed 144 × 132. The status row is about 32. The cell is the largest that fits 13 columns
  wide and 23 rows high (play area plus frame) in the rest, rounded down to 8 device pixels:
  step 8 / ratio points, selected by `resolution` media queries for 1×, 2× and 3×.
- **Rationale**: Feature 003 needs each cell to be 8 × 8 art pixels of whole screen pixels.
  Steps of 8 points would give 16 on a 375 × 667 phone: the play area would be 50 % of the
  height, failing SC-002. Device-pixel steps give 20 there (63 %) and 16 on the 360 × 550
  minimum (61 %). The 132 pad fits in 25 % of 550 (137).
- The home indicator inset is part of the controller's height and so of its 25 %.
- Fractional ratios (for example 2.625) use the 2× step; edges may differ by a device pixel.
- **Alternative**: Free fractional cell size (blurry, uneven grid on every phone).

## R5 — No scroll, zoom, selection or menus

- **Decision**: Under `(pointer: coarse)`: `touch-action: none`, `overscroll-behavior: none`,
  `user-select: none`, `-webkit-touch-callout: none` and transparent tap highlight on the page;
  `oncontextmenu` prevented on the game container for touch; heights in `dvh`; viewport meta
  gets `viewport-fit=cover` and padding uses `env(safe-area-inset-*)`.
- **Rationale**: Platform CSS covers pinch, double-tap, pull-to-refresh and long press.
  `touch-action` does not stop `click`, so Start keeps working. `maximum-scale` is not added.
- **iOS Safari**: CSS alone is not trusted there. WebKit reports describe double-tap zoom despite
  `touch-action: none` and zooming from gesture events by default; the sources are mostly old and
  mixed. The owner approved a JavaScript guard (2026-12-04).
- **Guard** (`wwwroot/js/touch.js`), active only while `(pointer: coarse)` matches, with
  non-passive listeners on the document:
  - `gesturestart`, `gesturechange`, `gestureend`: cancelled (pinch).
  - `touchmove`: cancelled (scroll, rubber band, pinch).
  - `touchstart` inside an element marked `data-touch-surface` (the game screen's play area,
    status row and controller): cancelled (double-tap zoom, long press). Pointer events still
    arrive. Buttons that rely on `click`, such as Start, are not inside such an element.
  - `touchend` outside buttons, within 300 ms of the previous one: cancelled (double-tap zoom on
    splash and title).
  - `dblclick`: cancelled.
- The activation that unlocks sound (R6) is not affected by cancelling these events.
- **Limit**: system gestures of iOS cannot be blocked by a page.
- **Alternative**: `user-scalable=no` (ignored by iOS Safari for pinch).
- Preventing the context menu must not change desktop right-click, so it is applied only inside
  the touch controls and by the CSS above.
- The guard is loaded from `index.html`, like `audio.js`, so it also covers the splash.

## R6 — Sound on phones (existing defect)

- **Finding** (from reading `audio.js`; not yet reproduced on a device): the unlock handler
  listens for `pointerdown` and `keydown`, calls `resume()` once and removes itself. For touch,
  browsers count the activation at `pointerup`/`touchend`/`click`, not at `pointerdown`, so the
  only attempt would be refused and the game would stay silent.
- **Decision**: Also listen for `pointerup`, `touchend` and `click`, and keep listening: each
  gesture resumes the context if it is not running, unless the player has paused or the tab is
  hidden. This also recovers after iOS interrupts audio (phone call).
- The ringer switch on iOS may still mute web audio; accepted by the spec.

## R7 — Splash and title on phones

- **Decision**: In the touch layout, set their sizes directly: cell 16, logo at 6 points per
  font pixel, copyright at 2 (150 font pixels, 300 points, fits 360), Start at least 48 high.
- **Rationale**: Today's formula gives the smallest cell (8) on a narrow screen, which makes
  Start about 24 high.

## R8 — Rendering cost

- **Decision**: The controller is its own component. It tells the page to re-render only when
  `TouchController` reports a change, and plays the returned audio commands.
- **Rationale**: `pointermove` can fire 120 times a second; the play area is 231 cells.
- The component implements its own event handling so an unchanged move renders nothing.
