# Implementation Plan: More Music

**Branch**: `010-more-music` | **Date**: 2026-12-05 | **Spec**: [spec.md](./spec.md)

## Summary

Two new songs are written as note patterns in Core. The level decides the song. The sound
director asks the player for a track number, and `js/audio.js` keeps one buffer per track.

## Technical Context

**Language/Version**: C# 14 / .NET 10, one existing ES module. No new packages or files to
download. **Storage**: N/A. **Testing**: xUnit; headless Chrome; the owner's ears.

**Performance Goals**: first music starts as today; later songs are rendered in the background
in small pieces with pauses, without visible stutter. **Constraints**: download growth under
10 KB.

## Constitution Check

| Principle | Check |
|-----------|-------|
| I. Test-First | Songs, level-to-song, director and session in Core (C66–C69), tests first; page and module checked from the repository (C70). |
| II. Security & Privacy | Nothing collected or stored. |
| III. Simplicity | No song choice, fading or settings. |
| IV. Ask Before Major Decisions | Owner chose number of songs, change by level and style. The existing audio module gets a track argument; no new module. No push without approval. |
| V. Zero Install | Unchanged. |
| VI. Original Content Only | New songs written note by note for this project; recorded in `CREDITS.md`. |

**Result**: PASS.

## Design

- `Song.BrickRush` (D minor, 180 BPM, 24 bars) and `Song.LastRow` (E minor, 200 BPM, 28 bars);
  both tempos give whole samples per step. `Song.Playlist` holds the three in order, and
  `Song.TrackForLevel(level)` is `(level - 1) / 2` modulo three.
- `AudioCommand.StartMusic(Track)`. `SoundDirector.OnLevel(level)` sends it only when the track
  changes while music plays. A new game goes back to track 0.
- `audio.js`: a map of tracks. A start of a track that cannot play yet is remembered, and the
  current music goes on until it can.
- The page renders the first song as today, then the others one at a time, in pieces of 0.125 s
  with a short wait between them.
