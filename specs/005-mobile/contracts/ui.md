# Contract: Game page (feature 005 changes)

[The 004 UI contract](../../004-start-screen/contracts/ui.md) still holds. Everything below
applies under `(pointer: coarse) and (orientation: portrait)`. Otherwise the new elements are
not displayed and the page looks as before.

## Game screen, top to bottom

| Part | Content |
|------|---------|
| Status row | `score`, `rows`, `level` on one line, then a speaker icon `data-testid="sound-state"` (crossed while off, with screen-reader text "Ljud: av" or "Ljud: på") |
| Play area | As before, with frame; "PAUS" overlay as before |
| Controller | `data-testid="controller"` |

Not displayed: the "DropZone" heading, the `pause`, `restart` and `sound` buttons and `hint`.

## Controller

| Element | Identifier | Look and size |
|---------|------------|---------------|
| Directional pad | `data-testid="dpad"` | Left side. A cross in ink and stone, arrows on left, right and down; the up arm is plain. Touch area 144 × 132 |
| SELECT | `data-testid="touch-select"` | Middle. Small bar with label "SELECT"; touch target at least 48 × 48 |
| START | `data-testid="touch-start"` | Middle, right of SELECT. Same, label "START" |
| A | `data-testid="touch-a"` | Right side. Round pixel-art button in coral, label "A", at least 64 × 64 |

- A pressed part carries the class `pressed` and is drawn sunk. For the pad, only the pressed arm.
- Each control has `role="button"` and an accessible name ("Vänster", "Höger", "Snabbare",
  "Rotera", "Paus eller ny omgång", "Ljud"). None takes focus.
- Height: `min(25dvh, 140px + bottom safe area)`, including the safe area.

## Game over

`status` is shown as a panel over the play area, with an extra line "START: ny omgång" that is
displayed only in the touch layout.

## Splash and title

Same content as feature 004, sized for the phone (research R7). Start is at least 48 high. No
controller.

## Page behavior (any touch device)

No scrolling, zooming, pull-to-refresh, text selection, long-press menu or tap highlight.
Provided by CSS and by `wwwroot/js/touch.js` (research R5). The game screen's status row, play
area and controller carry `data-touch-surface`; no `click` button is inside them. The module has
no exports that C# calls and does nothing when the main pointer is not touch.
