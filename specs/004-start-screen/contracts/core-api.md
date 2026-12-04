# Contract: Core additions (feature 004)

Builds on the 002 and 003 core contracts. Numbering continues at C23.

## FallingBlockGame

```csharp
public bool IsPaused { get; }
public bool Pause();   // true if the status changed (only from Running)
public bool Resume();  // true if the status changed (only from Paused)
```

**C23**: While paused, `Advance` returns `false` and changes nothing; `PressHorizontal`,
`Rotate` and `SetSoftDrop` have no effect. `Pause` releases held input. After `Resume` the next
fall step comes after exactly the time that was left. `Pause` at game over returns `false`.
`Restart` always leaves `Running`.

## SoundDirector

```csharp
public IReadOnlyList<AudioCommand> OnGameStart();
public IReadOnlyList<AudioCommand> OnPause();
public IReadOnlyList<AudioCommand> OnResume();
// OnLocks, OnGameOver, OnRestart, ToggleMute, Replay remain. OnInteraction is removed.
// AudioCommand gains PauseAudio and ResumeAudio.
```

**C24**:

| Call | Commands |
|------|----------|
| `OnGameStart` | `StartMusic` |
| `OnPause` (not paused) | `PauseAudio` |
| `OnResume` (paused) | `ResumeAudio` |
| `OnPause` / `OnResume` otherwise | none |
| `OnRestart` while music runs | `StopMusic`, `StartMusic`, plus `ResumeAudio` if paused |
| `OnRestart` after game over | `StartMusic` |
| `ToggleMute` | `SetMuted`; never resumes audio |
| `Replay` | `SetMuted(true)` if muted, `StartMusic` if playing, `PauseAudio` if paused, in that order |

## GameSession

```csharp
public sealed class GameSession
{
    public static readonly TimeSpan SplashDuration;     // 3 s
    public static readonly TimeSpan TitleFadeDuration;  // 1 s

    public GameSession(FallingBlockGame? game = null);

    public Screen Screen { get; }
    public bool TitleReady { get; }
    public FallingBlockGame Game { get; }
    public bool Muted { get; }

    public bool AdvanceIntro(TimeSpan elapsed);          // true if Screen or TitleReady changed
    public SessionUpdate Advance(TimeSpan elapsed);      // game time; nothing outside Screen.Game
    public IReadOnlyList<AudioCommand> Start();
    public IReadOnlyList<AudioCommand> TogglePause();
    public IReadOnlyList<AudioCommand> Restart();
    public IReadOnlyList<AudioCommand> ToggleMute();
    public IReadOnlyList<AudioCommand> ReplaySound();
}

public readonly record struct SessionUpdate(bool Changed, IReadOnlyList<AudioCommand> Commands);
```

Intro time and game time are separate calls because the page treats long gaps differently
(research.md R4).

**C25 intro**: A new session is on `Splash`. `Title` comes at 3 s and `TitleReady` at 4 s of
`AdvanceIntro`, however the time is split. Nothing else leaves the title.

**C26 start**: `Start` before `TitleReady`, or on the game screen, does nothing and returns no
commands. Otherwise the screen becomes `Game`, a new game begins and the commands are
`OnGameStart`'s. Before that, `Advance` changes nothing.

**C27 pause and restart**: `TogglePause` and `Restart` do nothing outside the game screen.
`TogglePause` also does nothing at game over. Restart while paused gives a running game.

**C28 sound after time passes**: `Advance` returns one effect per lock and `StopMusic` once at
game over, as the page did in 003. `ToggleMute` works on every screen.
