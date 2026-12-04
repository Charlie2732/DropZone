# Contract: DropZone.Core public API

The surface the Blazor UI (and the tests) depend on. Names are binding; implementation is not.

```csharp
namespace DropZone.Core;

public sealed class PlayArea
{
    public PlayArea(int columns = 7, int rows = 11);   // throws ArgumentOutOfRangeException
    public int Columns { get; }
    public int Rows { get; }
    public int CenterColumn { get; }                    // Columns / 2
    public int BottomRow { get; }                       // Rows - 1
}

public readonly record struct GridPosition(int Column, int Row);

public enum BlockState { Falling, Landed }

public sealed class FallingBlockGame
{
    public FallingBlockGame(PlayArea? playArea = null, TimeSpan? stepInterval = null);
    // defaults: new PlayArea(), 500 ms; non-positive interval throws ArgumentOutOfRangeException

    public PlayArea PlayArea { get; }
    public TimeSpan StepInterval { get; }
    public GridPosition BlockPosition { get; }
    public BlockState BlockState { get; }
    public bool IsLanded { get; }

    public bool Advance(TimeSpan elapsed);   // true if position or state changed;
                                             // negative elapsed throws ArgumentOutOfRangeException
    public void Restart();
}
```

## Guarantees

| # | Guarantee | Spec |
|---|-----------|------|
| C1 | After construction and after `Restart()`: position `(CenterColumn, 0)`, state `Falling`. | FR-003, FR-009 |
| C2 | `Advance` moves the block down at most one row per whole `StepInterval`; never up or sideways. | FR-004 |
| C3 | Row never exceeds `BottomRow`; position always inside the play area. | FR-006 |
| C4 | A step attempted from `BottomRow` sets state `Landed`; further `Advance` calls change nothing and return false. | FR-007 |
| C5 | Same total elapsed time ⇒ same position/state, regardless of how it is split across calls. | FR-008 |
| C6 | With defaults, the block reaches `BottomRow` after exactly 5.0 s of total elapsed time (10 steps) and becomes `Landed` at 5.5 s (the next step, per spec acceptance scenario 3). | FR-005, SC-003 |
