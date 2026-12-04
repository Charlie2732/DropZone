# Research: Fullscreen and Centered Heading

## R1 — Reaching the browser's fullscreen

- **Decision**: A new module `wwwroot/js/fullscreen.js` (owner-approved 2026-12-04) that makes
  `document.documentElement` fullscreen, with the `webkit` prefixed names as fallback. C# calls
  `toggle` synchronously (`IJSInProcessObjectReference`) from the click and key handlers.
  `fullscreenchange` is reported back to C#.
- **Rationale**: Blazor has no fullscreen API. Browsers allow a request only shortly after a
  player action. Making the whole document fullscreen keeps all styles and the error banner.
- **Alternatives**: Let the module listen for the click and F itself (input mapping outside
  tests). Fullscreen on `.game` only (page background and error banner behave differently).

## R2 — What the button does where

- **Decision**: The module reports three facts: the browser can make the page fullscreen, the
  device is an iPhone (or iPod), the page runs from the home screen. Core decides:
  from home screen → no button; else can fullscreen → toggle; else iPhone → help panel; else no
  button. F follows the button.
- **Rationale**: Asking what the browser can do stays right if iPhone gains support. Only the
  last step needs the browser string, since the spec wants the panel on iPhone alone. A web
  search (2026-12-04) found no element fullscreen on iPhone, mostly from secondhand sources.
- Home screen is recognized by `(display-mode: standalone)` or `navigator.standalone`.
  `(display-mode: fullscreen)` is not used: it also matches during ordinary fullscreen.
- Other browsers on iPhone cannot make the page fullscreen either and get the same panel.

## R3 — The F key

- **Decision**: `FullscreenKey.IsToggle`: key `f` or `F`, not a repeat, no Ctrl, Alt or Meta.
  Shift is allowed. Esc is left to the browser.
- **Rationale**: Ctrl+F stays the browser's search. Browsers leave fullscreen on Esc by
  themselves and do not let a page prevent it.

## R4 — The help panel and pause

- **Decision**: `GameSession` owns `HelpOpen`. Opening pauses a running game through the usual
  pause (music included) and remembers that it did; closing resumes only then. While open,
  `Start`, `Restart`, `TogglePause` and `PressStart` do nothing. The page releases held input,
  ignores movement keys, and closes the panel on Esc.
- **Rationale**: The rules stay testable, and no key or button can start the game behind the
  panel.
- **Alternative**: A flag in the page (untested pause rules).

## R5 — Button and layout

- **Decision** (placement approved 2026-12-04): computer: a button in the side panel under Ljud
  and a key hint "F fullskärm"; phone game screen: an icon at the end of the status row; title
  screen, both: an icon in the top right corner. The icon is four pixel corners pointing out
  (enter) or in (leave).
- The visible desktop text stays "Fullskärm" in both states: "Lämna fullskärm" would widen the
  side panel. The accessible name is "Fullskärm" or "Lämna fullskärm", and for the panel offer
  "Fullskärm".
- The phone button is drawn 44 wide and as high as the next box, inside the 32 high status row.
  Its 44 × 44 target is an unseen area reaching a little below the row, where there is no other
  target. (First drawn 44 high, hanging over the frame; changed after the owner's phone test.)
- **Heading**: `.board` becomes a two-column grid; heading and play field share the first column.
- **Cell size in fullscreen on a computer**: `min(100vh / 25, 100vw / 24)` (the layout is 24.9
  cells high; the window budget of 26 leaves slack), rounded down to 8 device pixels, with
  `resolution` queries for 1.25×, 1.5×, 1.75× and 2×. With the window's steps of 8 CSS pixels a
  1920 × 1080 screen at 150 % would get the same cell 24 in both, failing SC-004; with device
  steps it gets 26.7. The window formula is unchanged (FR-017). The phone layout already follows
  the visible height and needs no new rule.

## R6 — Home screen

- **Decision**: `manifest.webmanifest` with `display: standalone` and relative `start_url`,
  `scope` and icon paths (GitHub Pages serves the game under a sub path). In `index.html`:
  manifest link, `apple-touch-icon` (180), `apple-mobile-web-app-capable`,
  `mobile-web-app-capable`, `apple-mobile-web-app-title`, status bar style `black`, theme color.
- **Rationale**: iOS needs the touch icon as PNG and opens a standalone page below an opaque
  status bar. Existing safe area padding covers notch and home indicator.
- Android uses the same manifest. That is not a goal, but it works the same way.
- No service worker: offline play is out of scope. New builds are picked up as in the browser
  (versioned stylesheet links, fingerprinted scripts).
- **Alternative**: `display: fullscreen` (iOS falls back to standalone; on Android the button's
  home screen check would be ambiguous, R2).

## R7 — The icon

- **Decision** (motif approved 2026-12-04): a T block falling toward a row of blocks, on the
  dark board inside an inset brick frame. Drawn as `img/icon.svg` on a 32 × 32 grid with crisp
  edges, then rendered once to PNG with a headless browser: 192 and 512 at whole scales, 180 as
  160 centered on ink.
- **Rationale**: The SVG is checked against the palette like other graphics; a test decodes the
  PNG files and checks size, full opacity and palette colors. No image tool or package is added.
- The frame is inset because iOS rounds the corners of the icon.
