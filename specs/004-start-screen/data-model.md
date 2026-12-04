# Data Model: Splash Screen, Title Screen and Pause

## Screen

`Splash` → `Title` → `Game`. Forward only; a page reload starts over.

| From | To | When |
|------|----|------|
| Splash | Title | 3 s of session time |
| Title | Game | `Start()` after the title has been shown for 1 s (`TitleReady`) |

Time beyond the 3 s in the same `Advance` call counts toward the fade.

## GameStatus

`Running`, `Paused` (new), `GameOver`.

| From | To | When |
|------|----|------|
| Running | Paused | `Pause()` |
| Paused | Running | `Resume()` or `Restart()` |
| Running | GameOver | a new block does not fit (unchanged) |
| GameOver | Running | `Restart()` |

While `Paused`: block, stack, score, rows, level and the fall timer are frozen; held input is
released.

## GameSession

| Field | Meaning |
|-------|---------|
| `Screen` | Current screen |
| `TitleReady` | Title fade is over; Start counts |
| `Game` | The `FallingBlockGame` shown on the game screen |
| `Muted` | Sound setting, from the `SoundDirector`; kept across screens |

## SoundDirector

| Field | Meaning |
|-------|---------|
| `Muted` | Unchanged |
| `MusicPlaying` | Music is running or paused; false before the first start and after game over |
| `Paused` | Audio is suspended by a player pause |

`HasInteracted` is removed.
