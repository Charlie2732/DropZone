# Contract: Core (feature 007 additions)

Earlier core contracts (C1–C38) still hold, except as noted:

- C7/C8: after a lock that fills rows, removal and spawn happen 300 ms later (C41, C42).
- C35: `Restart` no longer keeps a queued shape (C40).
- `Current` is `null` at game over **and** while clearing.

```csharp
public sealed class ShapeBag(Random random)
{
    public ShapeKind Draw();
    public void Reset();
}

public readonly record struct ClearedCell(GridPosition Position, ShapeKind Shape);
public sealed record RowClear(IReadOnlyList<int> Rows, IReadOnlyList<ClearedCell> Cells);
public sealed record ActiveClear(int Id, RowClear Clear, TimeSpan Age, int Flashes);

public sealed class RowClearTimeline
{
    public static readonly TimeSpan Step;       // 50 ms
    public static readonly TimeSpan Lifetime;   // 900 ms
    public IReadOnlyList<ActiveClear> Active { get; }
    public void Add(RowClear clear);
    public bool Advance(TimeSpan elapsed);
    public void Clear();
}

public sealed class FallingBlockGame
{
    public static readonly TimeSpan RowClearDelay;   // 300 ms
    public RowClear? Clearing { get; }
    public IReadOnlyList<ActiveClear> Effects { get; }
}

namespace DropZone.Core.Presentation;

public readonly record struct Particle(double X, double Y, double VelocityX, double VelocityY, ShapeKind Shape);

public static class RowClearAnimation
{
    public static bool IsLit(ActiveClear effect);
    public static double RowOpacity(ActiveClear effect);       // reduced motion: 1 → 0 over the stop
    public static IReadOnlyList<Particle> Particles(RowClear clear);
    public static double? BurstSeconds(ActiveClear effect);    // null before the burst
    public static double ParticleOpacity(ActiveClear effect);
    public static double ShakeOffset(ActiveClear effect);      // cells, sideways
    public static bool ShowsBoom(ActiveClear effect);
}
```

| Id | Guarantee |
|----|-----------|
| C39 | Counting from a new or reset bag, every block of seven draws holds each shape once. Over many seeds every shape occurs at every place in a round. The same seed gives the same draws. |
| C40 | With the default source, the first seven blocks of every new game, also after a restart in the middle of a round, are the seven shapes once each. After `Restart` no shape queued earlier is used; current and next are freshly drawn. `NextShape` still always is the block that comes next. |
| C41 | A lock that fills rows updates score, rows, level and speed and records its lock event at once. `Clearing` holds exactly the full rows and their cells, the stack still contains them, `Current` and `Landing` are `null`, `NextShape` is unchanged, soft drop is off. A lock without full rows behaves as before. |
| C42 | After `RowClearDelay` of running time, not before, the rows are removed as before (C7), `Clearing` is `null` and the next block spawns with a full fall interval ahead, or the game is over (C9). The result does not depend on how time is split across calls (C10). |
| C43 | While clearing, rotation and movement change no block. A direction pressed or kept held is remembered and a released one forgotten; no move is queued. A direction held when the block spawns repeats after its remaining delay; soft drop pressed during the stop and still held applies to the new block. |
| C44 | Pause during clearing freezes the clear timer and effects; resume continues them. `Restart` removes `Clearing` and all effects and starts with an empty stack. |
| C45 | A clear appears in `Effects` at its lock with age 0 and is removed at `Lifetime`. Age advances only while not paused, also after game over, in steps of `Step`. `Advance` returns `true` whenever an age step passes or an effect ends. Several effects age independently. No more than three flashes begin within any second. |
| C46 | `IsLit` is true exactly in the flashes the clear was given (0–100 ms, 200–300 ms). `RowOpacity` falls from 1 towards 0 during the stop. `BurstSeconds` is `null` below 300 ms and then counts from 0. `ParticleOpacity` is 1 for the first 200 ms of the burst and then falls, reaching 0 at 900 ms of age. |
| C47 | `Particles` gives four per cleared cell, with the cell's shape, starting inside that cell, within the speed limits of data-model.md; the same clear gives the same particles; they do not all move alike. |
| C48 | `ShakeOffset` is non-zero only for four rows between 300 and 600 ms, at most 0.5 cells, changing side and fading out; it is 0 otherwise. `ShowsBoom` is true only for four rows from 300 ms until the end. |
