# Implementation Plan: Fullscreen and Centered Heading

**Branch**: `008-fullscreen` | **Date**: 2026-12-04 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/008-fullscreen/spec.md`

## Summary

The heading moves over the play area, a fullscreen button and the F key are added, and the game
can be put on the iPhone home screen.

- Core: pure rules for what the button does in a given browser (`FullscreenOffer`), which key
  press means fullscreen (`FullscreenKey`), and a help panel state in `GameSession` that pauses
  and resumes the game. All unit-tested first.
- Web: a new module `js/fullscreen.js` (approved by the owner 2026-12-04) asks the browser what it
  can do, toggles fullscreen and reports changes. `Game.razor` draws the button and the panel.
- Layout: CSS grid puts the heading in the play area's column. In fullscreen on a computer the
  cell size uses the room slightly better and steps in whole device pixels.
- Home screen: a web app manifest, Apple meta tags and an original pixel-art icon.

## Technical Context

**Language/Version**: C# 14 / .NET 10 (`net10.0`), CSS and one small ES module.

**Primary Dependencies**: Blazor WebAssembly. No new packages.

**Storage**: N/A.

**Testing**: xUnit (`DropZone.Core.Tests`), including checks of the manifest, `index.html` and the
icon files. Manual checks in browsers and on phones via [quickstart.md](./quickstart.md).

**Target Platform**: Evergreen desktop browsers; current Safari on iOS and Chrome on Android;
the iPhone home screen.

**Project Type**: Browser game (Blazor WASM single page + class library)

**Performance Goals**: steady 60 fps as before; new layout within 1 s of entering or leaving
fullscreen (SC-003).

**Constraints**: download growth for a game load under 10 KB; no new colors; no scrolling; the
controller no taller; play area cells in a window unchanged.

**Scale/Scope**: about 3 new Core types, 1 changed Core class, 1 new module, 2 new and 3 changed
web files, 5 new static files.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Principle | Check | Pre-research | Post-design |
|-----------|-------|--------------|-------------|
| I. Test-First | Button offer, key mapping and help panel pause rules are in Core (C49–C53), tests first; manifest, tags and icons are tested from the repository (C54). Markup, CSS and the module get manual checks. | ✅ | ✅ |
| II. Security & Privacy | No data is collected or saved. The browser string is only read locally to recognize an iPhone. | ✅ | ✅ |
| III. Simplicity | No service worker, offline cache, settings or new dependency. | ✅ | ✅ |
| IV. Ask Before Major Decisions | The owner approved the new module, the button placement, the icon motif, the desktop fullscreen layout and the iPhone panel (2026-12-04). No push or deploy without approval. | ✅ | ✅ |
| V. Browser-Native, Zero Install | The game still runs from a URL. The home screen copy is optional. | ✅ | ✅ |
| VI. Original Content Only | Own pixel art and font, existing palette; recorded in `CREDITS.md`. Apple's own icons are not copied. | ✅ | ✅ |
| Platform: mobile/touch scope | Required by this spec. | ✅ | ✅ |
| Platform: tech stack and JS rule | One new project-owned module without game rules, approved. | ✅ | ✅ |
| Platform: performance targets stated | Yes (above). | ✅ | ✅ |

**Result**: PASS, no violations.

## Project Structure

### Documentation (this feature)

```text
specs/008-fullscreen/
├── plan.md
├── research.md          # R1–R7
├── data-model.md
├── quickstart.md
├── contracts/
│   ├── core-api.md      # guarantees C49–C54
│   └── ui.md
├── checklists/requirements.md
└── tasks.md             # /speckit-tasks, not created here
```

### Source Code (repository root)

```text
src/
├── DropZone.Core/
│   ├── GameSession.cs                  # changed: help panel
│   ├── Input/FullscreenKey.cs          # new
│   └── Presentation/FullscreenOffer.cs # new: FullscreenOffer, BrowserDisplay
└── DropZone.Web/
    ├── Display/BrowserFullscreen.cs    # new: wrapper for the module
    ├── Components/FullscreenIcon.razor # new: pixel icon, enter and leave
    ├── Components/HomeScreenHelp.razor(.css)  # new: the panel
    ├── Pages/Game.razor(.css)          # changed
    ├── Program.cs                      # changed: register the wrapper
    └── wwwroot/
        ├── js/fullscreen.js            # new
        ├── manifest.webmanifest        # new
        ├── img/icon.svg                # new: icon source
        ├── img/icon-180.png, icon-192.png, icon-512.png  # new
        └── index.html                  # changed: manifest and Apple tags
tests/DropZone.Core.Tests/
├── Input/FullscreenKeyTests.cs         # new (C50)
├── HelpPanelTests.cs                   # new (C51–C53)
└── Presentation/
    ├── FullscreenOfferTests.cs         # new (C49)
    └── HomeScreenAssetTests.cs         # new (C54)
CREDITS.md                              # changed: icon and button graphics
```

**Structure Decision**: Keep the three existing projects.

## Design Notes

- **Order of work** follows the spec priorities: fullscreen (US1), heading (US2), home screen
  and iPhone panel (US3).
- The page never assumes a request succeeded. Only the browser's change event sets the state, so
  Esc, the back gesture and refusals need no special handling.
- The module's `toggle` is called synchronously from the click or key handler, before anything is
  awaited, so the browser still sees the player's action.
- The `.title` selector of the touch layout changes, since the game heading moves into `.board`.

## Risks

- A side panel with one more button and key hint is taller. At small windows it may become taller
  than the play area and be cut off. Checked in quickstart V3; if it happens, the hint spacing is
  tightened, and any larger change goes to the owner.
- iPhone behavior (panel, home screen, icon, sound from the icon) can only be verified on a real
  iPhone (V9–V11).
- Newer iPhones may gain element fullscreen. The button then toggles fullscreen by itself, since
  the offer follows what the browser reports.

## Measured during implementation (2026-12-04)

Headless Chrome on the development laptop, published builds, against the build before this
feature.

| Measure | Before | After |
|---------|--------|-------|
| Tests | 547 | 597 |
| Download (Brotli, without icons) | 2 165 062 B | 2 175 323 B (+10 261 B) |
| Cell in 1920 × 950, 1366 × 650, 1280 × 600 windows | 32, 24, 16 | 32, 24, 16 |
| Cell in fullscreen 1920 × 1080 at 100 % / 150 % | – | 40 / 26.7 |
| Cell and controller on 360 × 550, 390 × 844, 430 × 930 | 16, 28, 32 | unchanged |
| Heading off the middle of the play field | whole layout | 0 px |

- The download target "under 10 KB" is **missed by 21 B** if 1 KB is 1024 B (10.02 KB). About
  3.7 KB of the growth is in the trimmed `System.Threading` assembly.
- At game over the taller side panel clipped the heading in a 650 high window. The key hint
  lines were tightened (no gap, less padding), which fits it. At heights 624–630 the top of the
  heading is still clipped by about 3 px at game over (before this feature: fits).
- Headless Chrome grants only one real fullscreen request per page. One real round trip was
  checked; repeated switching, F, and leaving by the browser were checked with a stand-in.
- Not run: Firefox (not installed), a real Esc key in fullscreen, and quickstart V8–V11 on
  real phones.

## Decisions for owner review (minor, reversible; Constitution IV)

- The key hint lines now sit without gaps, so the side panel fits (see "Measured").
- The desktop button always reads "Fullskärm"; its icon and screen reader name change (R5).
- Chrome and other browsers on iPhone get the same panel as Safari (R2).
- While the panel is open, game keys and Start do nothing; Esc or "Stäng" closes it (R4).
- On Android a copy added to the home screen also opens without bars and without the button (R6).
- Constitution "Platform" still lists only `audio.js` as a module, although `touch.js` and now
  `fullscreen.js` are approved. A wording patch can be made with `/speckit-constitution`.

## Complexity Tracking

No violations.
