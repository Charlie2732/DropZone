# Core Contract: More Music

| Id | Guarantee |
|----|-----------|
| C66 | The two new songs use all four voices and all drums, stay in their minor key (with the raised seventh), last at least 30 s, loop cleanly, never clip, and each is faster than the one before. The first theme is unchanged. |
| C67 | `TrackForLevel`: levels 1–2 → 0, 3–4 → 1, 5–6 → 2, then repeating. |
| C68 | The director starts the new track when the level's track changes while music plays, and nothing otherwise. A new game starts track 0; `Replay` restates the current track. |
| C69 | The session reports the change with the lock that raised the level. |
| C70 | The player passes the track to the module, the page prepares all songs, and the module keeps the current music until a wanted track can play. |
