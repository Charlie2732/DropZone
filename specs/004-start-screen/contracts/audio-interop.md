# Contract: audio module (feature 004 changes)

[The 003 contract](../../003-nes-retro-style/contracts/audio-interop.md) still holds, plus:

| Export | Behavior |
|--------|----------|
| `pauseAudio()` | Remember that audio is paused and suspend the context. |
| `resumeAudio()` | Clear the flag and resume the context, unless the tab is hidden. |

- The `visibilitychange` and first-gesture handlers resume the context only when not paused.
- Both exports do nothing without a context. The module still holds no game rules.
- `AudioCommand.PauseAudio` and `ResumeAudio` map to these exports.
