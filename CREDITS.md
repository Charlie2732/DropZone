# Credits and asset origins

Every graphic, font, color, sound and piece of music in DropZone is listed here with its origin
and license (Constitution VI). DropZone uses no third-party assets.

## Pixel font

Original work made for DropZone (feature 003). A 5 × 7 bitmap font drawn glyph by glyph for this
project; it is not copied from or traced over any existing font.

- Source: `src/DropZone.Core/Presentation/PixelFont.cs` (glyph data) and
  `src/DropZone.Web/Components/PixelText.razor` (drawing).
- License: same as the DropZone project.

## Palette

Original work made for DropZone (feature 003). 16 colors chosen for this project; not taken from
any game console's hardware palette or from any existing game.

- Source: `src/DropZone.Web/wwwroot/css/palette.css` (documented in
  `specs/003-nes-retro-style/research.md`, R11).
- License: same as the DropZone project.

## Frame graphic

Original work made for DropZone (feature 003). A brick tile drawn by hand as SVG rectangles in four
palette colors.

- Source: `src/DropZone.Web/wwwroot/img/frame.svg`.
- License: same as the DropZone project.

## Phone graphics

Original work made for DropZone (feature 009): a 7 × 7 pixel pause icon (two bars, or a triangle while
paused) and the gesture panel, drawn with CSS and the project's own pixel font. All in DropZone's palette.

- Source: `src/DropZone.Web/Components/PauseIcon.razor`, `GestureGuide.razor` and `GestureGuide.razor.css`.
- License: same as the DropZone project.

## Fullscreen graphics and home screen icon

Original work made for DropZone (feature 008): a 7 × 7 pixel fullscreen icon (four corners), a 9 × 11
pixel share symbol drawn for the iPhone instructions (not Apple's icon), and the home screen icon, a T
block falling toward a row of blocks inside a brick frame, on a 32 × 32 grid. All in DropZone's palette.

- Source: `src/DropZone.Web/Components/FullscreenIcon.razor`,
  `src/DropZone.Web/Components/HomeScreenHelp.razor` and `src/DropZone.Web/wwwroot/img/icon.svg`;
  `icon-180.png`, `icon-192.png` and `icon-512.png` in the same folder are renderings of that SVG.
- License: same as the DropZone project.

## Music

Original work made for DropZone (feature 003): "DropZone Theme", C minor, 160 BPM, 24 bars (36 s),
for two square-wave voices, a stepped triangle bass and noise drums. The melody was written note by
note for this project; it is not transcribed, adapted or derived from any existing tune. Only the
general 8-bit style is borrowed, not any specific piece.

- Source: the score is `Song.DropZoneTheme` in `src/DropZone.Core/Audio/Song.cs`; it is synthesized
  at runtime by `src/DropZone.Core/Audio/Synthesizer.cs`. No audio file is shipped.
- License: same as the DropZone project.
- Originality listening check (SC-003): TODO before merge, by the owner. At least 5 listeners who know
  classic 8-bit games hear the theme; none may name an existing tune or say it closely resembles one.

Feature 010 added two more songs, composed the same way for the same voices: "Brick Rush" (D minor,
180 BPM, 24 bars, 32 s) and "Last Row" (E minor, 200 BPM, 28 bars, 34 s). Neither is transcribed,
adapted or derived from any existing tune.

- Source: the scores of the two new songs are in `src/DropZone.Core/Audio/Song.Playlist.cs`.
- License: same as the DropZone project.

## Sound effects

Original work made for DropZone (feature 003). Both effects are synthesized at runtime from
parameters written for this project; no recording or sample is used and no audio file is shipped.

- **Landed** (0.12 s): a 12.5 % square-wave blip that drops from G4 to C3 over 60 ms, over a short
  low-rate noise thud.
- **Rows cleared** (0.45 s): a rising 25 % square-wave arpeggio C5–E♭5–G5–C6 (60 ms a note), then
  the C6 held and decaying, with a short high-rate noise sparkle at the start.
- Source: `Synthesizer.RenderEffect` in `src/DropZone.Core/Audio/Synthesizer.cs`.
- License: same as the DropZone project.
