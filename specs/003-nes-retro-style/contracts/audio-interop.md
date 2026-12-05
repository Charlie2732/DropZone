# Contract: audio JS module (`wwwroot/js/audio.js`)

This is the only JavaScript in DropZone. It is an ES module that the page loads with
`IJSRuntime.InvokeAsync<IJSObjectReference>("import", "./js/audio.js")`. It contains no game
rules: it only plays the buffers that C# gives it. Owner approval: 2026-12-04 (Constitution IV).

## Exports

| Function | Arguments | Returns | Behavior |
|----------|-----------|---------|----------|
| `init()` | none | `boolean` | Creates the `AudioContext` and a master `GainNode` with gain 1. Adds the one-time `pointerdown` and `keydown` listeners on `document` that `resume()` the context. Adds a `visibilitychange` listener that suspends the context while the page is hidden and resumes it when visible. Returns `false`, and creates nothing, if Web Audio is missing or throws. |
| `loadEffect(name, pcm16, sampleRate)` | `string`, `Uint8Array`, `number` | none | Decodes 16-bit LE mono to an `AudioBuffer` and stores it under `name` (`"Landed"` or `"RowsCleared"`). |
| `appendMusic(track, pcm16, sampleRate, totalSamples, headSamples)` | `number`, `Uint8Array`, `number`, `number`, `number` | none | Adds a chunk to the buffer of that song (feature 010), which has `totalSamples` samples and is created on the first call. Once `headSamples` (6 s for the first song, 0 for the others) have arrived, the head can play on its own; once all samples have arrived, the song counts as ready. If its head is playing then, the looping source is scheduled to start exactly where the head ends, so the music continues without a gap or a jump. |
| `startMusic(track)` | `number` | none | Stops any music source and starts that song from sample 0: looping if it is ready, otherwise its head. If neither is ready, the wish is remembered, whatever plays goes on, and the song starts as soon as it can. |
| `stopMusic()` | none | none | Stops the music source and forgets a remembered start. |
| `playEffect(name)` | `string` | none | Plays the effect once. If the same effect is still playing, that one is stopped first, so effects never pile up (US4-4). |
| `setMuted(muted)` | `boolean` | none | Moves the master gain to 0 or 1 with `setTargetAtTime(…, 0.01)`. It is silent within 0.1 s and does not click (FR-018). |

## Rules

- Every export is a no-op after `init()` has returned `false`.
- `index.html` calls `init()` once while the game is still downloading: opening the audio device can block the page for up to about a second in some browsers (measured: 0.9 s in headless Edge), and this keeps that stall out of play. The game imports the same module instance, so `init()` then returns `true` at once.
- The C# caller wraps each call in a `try` and ignores `JSException`, so audio errors never
  reach the player (FR-021).
- The module has no other global state and no other listeners. It makes no network requests.
- Music and effects all go through the one master gain, so mute covers everything (FR-016).
