# Contract: Game page (feature 008 changes)

The contracts of features 004–007 still hold, except as stated here.

## Heading (computer and landscape)

On the game screen `h1` "DropZone" is the first part of `.board`, centered over the play field
(frame included). The side panel starts level with the play field, as before. In the phone layout
it is not displayed.

## Fullscreen button

Shown only when the offer is not None ([data-model](../data-model.md#fullscreenoffer)). A real
`button`; after a click the game container gets the focus back.

| Place | Identifier | Look |
|-------|------------|------|
| Side panel, under Ljud | `data-testid="fullscreen"` | Like the Ljud button: pixel icon and "Fullskärm" |
| Phone status row, last | `data-testid="touch-fullscreen"` | Icon only; drawn as high as the next box; unseen target 44 × 44; row height unchanged |
| Title screen, top right corner, clear of safe areas | `data-testid="title-fullscreen"` | Icon only; target at least 44 × 44 on touch |

- Icon: four pixel corners pointing outward when pressing will enter, inward when it will leave.
- Accessible name: "Fullskärm", or "Lämna fullskärm" while fullscreen.
- Not on the splash screen. In the phone layout the side panel button is not displayed; elsewhere
  the status row button is not displayed.
- Key hints get a line "F fullskärm" when the offer is not None.

## Phone speaker (fix after the owner's phone test)

`sound-state` in the status row is a `button` (before: only an indicator, so a tap did nothing).
A tap turns sound off or on, as SELECT does; `aria-pressed="true"` while off. Same look and
44 × 44 target as `touch-fullscreen`; row height unchanged. Both buttons are drawn inside the
row, level with the score and the next box, and never over the frame.

## Keys

F as in C50, on every screen. While the help panel is open, only Esc (close), F (close) and M
act.

## Fullscreen state

- `.game` carries the class `is-fullscreen` while the browser reports fullscreen.
- On every change, held keys and touches are released.
- Outside the phone layout, `.game.is-fullscreen` uses the cell size of research R5.

## Help panel (offer HomeScreenHelp)

`data-testid="home-help"`, `role="dialog"`, `aria-modal="true"`, covering the screen with an ink
backdrop and a beveled panel in pixel font:

- heading "Fullskärm"
- "1. Tryck på Dela", with an own pixel share symbol (box with an arrow up)
- "2. Välj Lägg till på hemskärmen"
- "Öppna sedan spelet därifrån."
- button "Stäng", `data-testid="home-help-close"`, at least 44 high

Lines wrap so the panel fits 360 wide. The fullscreen button or F opens it.

## Module `js/fullscreen.js`

| Export | Does |
|--------|------|
| `init(listener)` | Returns `{ canFullscreen, isIPhone, fromHomeScreen, isFullscreen }`; calls `listener.invokeMethodAsync("OnFullscreenChanged", bool)` on each change |
| `toggle()` | Leaves fullscreen if on, else requests it. A refusal is swallowed |
| `dispose()` | Removes the listeners |

If the module cannot load, the offer stays None and the game plays as before.

## Home screen

Name "DropZone", icon as research R7. Opens without browser bars, below the status bar.
