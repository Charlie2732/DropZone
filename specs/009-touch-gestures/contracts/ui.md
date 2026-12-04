# UI Contract: Touch Gestures

## Phone layout (`(pointer: coarse) and (orientation: portrait)`)

- Top to bottom: status row, play area. No `controller` element exists in any layout.
- Status row order: score, rows, level, next block, `touch-pause`, `sound-state`,
  `touch-fullscreen`.
- `touch-pause`: button, name "Paus" or "Fortsätt"; same size, bevel and 44 × 44 target as the
  other two. Hidden outside the phone layout and not usable at game over.
- `gestures`: unseen layer over the game screen, under the buttons, marked
  `data-touch-surface`.
- Game over panel hint: "Tryck för ny omgång".

## Guide panel (`gesture-guide`)

- Dialog over the whole screen, in the style of the home screen help.
- Heading "Så spelar du"; lines: "Tryck: rotera", "Dra i sidled: flytta",  "Dra nedåt: snabbare"; button "Spela". A click anywhere closes it.
- Shown when a game starts in the phone layout and the guide has not been seen.
- Keyboard: Enter or Esc closes it; M still toggles sound; other game keys do nothing.

## Page module (`js/touch.js`)

| Function | Result |
|----------|--------|
| `readScreen()` | `{ phone, cellWidth }`; `cellWidth` 0 when there is no play area |
| `guideSeen()` | `true` if remembered; `false` if unknown or storage fails |
| `rememberGuide()` | Stores the flag; failures ignored |

The zoom and scroll guard of 005 stays.

## Computer

No change in markup visible to the player, keys or behavior.
