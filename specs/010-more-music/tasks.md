# Tasks: More Music

Tests come first and must fail before their code (Constitution I).

- [X] T001 [US1] Write failing tests for C66 and C67 in tests/DropZone.Core.Tests/Audio/PlaylistTests.cs
- [X] T002 [US1] Compose `BrickRush` and `LastRow`, add `Playlist` and `TrackForLevel` in src/DropZone.Core/Audio/
- [X] T003 [US1] [US2] [US3] Write failing tests for C68 and C69 in tests/DropZone.Core.Tests/Audio/MusicChangeTests.cs
- [X] T004 [US1] Add the track to `StartMusic`, `OnLevel` to SoundDirector.cs and call it from GameSession.cs
- [X] T005 [US1] Write failing repository tests for C70 in tests/DropZone.Core.Tests/Presentation/MusicPageTests.cs
- [X] T006 [US1] Tracks in src/DropZone.Web/wwwroot/js/audio.js, AudioPlayer.cs and Pages/Game.razor
- [X] T007 Record the songs in CREDITS.md
- [X] T008 Check loading, switching and frame times in headless Chrome; render the songs to WAV files for listening
- [X] T009 Owner played on a phone past level 3, heard the change and approved commit and push (2026-12-05)

## Measured (T008, headless Chrome, release build, 1280×720)

- First music starts after about 5.4 s (current version: 5.6 s).
- All three songs ready 22 s after the game starts; 31 s with the CPU slowed four times.
- Longest frame while preparing: 38 ms (61 ms slowed); afterwards 38 ms (54 ms). None over 100 ms.
- Compressed download: 3.6 KB larger.
- Not measured: a real phone; a change of level by playing (covered by C69 in Core).
