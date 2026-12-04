# Contract: DropZone.Core public API (feature 002)

This is the surface the Blazor UI and the tests depend on. Names are binding; how the code works
inside is not. It replaces the 001 contract. `BlockState`, `BlockPosition` and `IsLanded` are
removed.

```csharp
namespace DropZone.Core;

public sealed class PlayArea
{
    public PlayArea(int columns = 11, int rows = 21);   // columns positive & odd, rows >= 4, else ArgumentOutOfRangeException
    public int Columns { get; }
    public int Rows { get; }
    public int CenterColumn { get; }
    public int BottomRow { get; }
    public bool Contains(GridPosition position);
}

public readonly record struct GridPosition(int Column, int Row);

public enum ShapeKind { Line, Square, Tee, LeftHook, RightHook, LeftStep, RightStep }

public static class Shapes
{
    public static IReadOnlyList<ShapeKind> All { get; }
    public static int BoxSize(ShapeKind kind);
    public static IReadOnlyList<GridPosition> Cells(ShapeKind kind, int rotation); // rotation 0..3, else ArgumentOutOfRangeException
}

public readonly record struct FallingPiece(ShapeKind Shape, int Rotation, GridPosition Origin)
{
    public IReadOnlyList<GridPosition> Cells { get; }
    public FallingPiece Moved(int columns, int rows);
    public FallingPiece RotatedClockwise();
}

public sealed class BlockStack
{
    public BlockStack(PlayArea playArea);
    public ShapeKind? this[int column, int row] { get; }
    public bool IsFree(GridPosition position);
    public bool Fits(FallingPiece piece);
    public void Lock(FallingPiece piece);      // InvalidOperationException if it does not fit
    public int ClearFullRows();
    public void Clear();
}

public static class Scoring
{
    public static int PointsFor(int rowsClearedAtOnce);   // 0..4, else ArgumentOutOfRangeException
    public static int LevelFor(int totalClearedRows);
    public static TimeSpan StepIntervalFor(int level);
    public static TimeSpan SoftDropInterval(TimeSpan normal);
}

public enum GameStatus { Running, GameOver }
public enum HorizontalDirection { Left, Right }

public sealed class FallingBlockGame
{
    public static readonly TimeSpan HorizontalRepeatDelay;    // 170 ms
    public static readonly TimeSpan HorizontalRepeatInterval; // 50 ms

    public FallingBlockGame(PlayArea? playArea = null, Func<ShapeKind>? nextShape = null);

    public PlayArea PlayArea { get; }
    public BlockStack Stack { get; }
    public FallingPiece? Current { get; }
    public GameStatus Status { get; }
    public bool IsGameOver { get; }
    public int Score { get; }
    public int ClearedRows { get; }
    public int Level { get; }
    public TimeSpan StepInterval { get; }
    public bool IsSoftDropping { get; }
    public HorizontalDirection? HeldDirection { get; }

    public bool Advance(TimeSpan elapsed);            // negative → ArgumentOutOfRangeException; true if anything visible changed
    public bool PressHorizontal(HorizontalDirection direction);   // true if the block moved
    public void ReleaseHorizontal(HorizontalDirection direction);
    public bool Rotate();                             // true if rotated
    public void SetSoftDrop(bool on);
    public void ReleaseAllInput();
    public void Restart();
}
```

## Guarantees

| # | Guarantee | Spec |
|---|-----------|------|
| C1 | **Spawn.** After construction, `Restart()` and every lock that does not end the game: `Current` = `(nextShape(), rotation 0, origin ((Columns − BoxSize)/2, 0))`. Its topmost cells are in row 0. `Restart` also empties the stack and sets Score = 0, ClearedRows = 0, Level = 1, soft drop off, no held direction. | FR-005, FR-018 |
| C2 | **Always inside.** At all times every cell of `Current` is inside the play area and not in a stack cell, whatever sequence of calls is made. | FR-010, SC-003 |
| C3 | **Move.** `PressHorizontal(d)` moves `Current` exactly one column in `d` if the result fits, otherwise nothing changes. In both cases `d` becomes `HeldDirection` (the latest press wins). `ReleaseHorizontal(d)` clears it only if `d` is the held one. | FR-006, US1-1..3 |
| C4 | **Hold-repeat.** While a direction is held, `Advance` repeats the move after `HorizontalRepeatDelay`, then every `HorizontalRepeatInterval`. Each repeat moves one column, or does nothing if blocked. | FR-007, US1-7 |
| C5 | **Rotate.** `Rotate()` replaces `Current` with `RotatedClockwise()` if it fits, otherwise nothing changes. The Square's cells are the same after rotation. | FR-008, US1-4/5 |
| C6 | **Fall.** `Advance` performs one fall step per whole current interval: `StepInterval`, or `SoftDropInterval(StepInterval)` while soft-dropping. A step moves `Current` down one row if it fits; otherwise it locks (C7). | FR-009, FR-012 |
| C7 | **Lock.** Locking writes `Current` into the stack with its shape. Then it clears full rows (C8), turns soft drop off (a held left/right direction is kept), and spawns the next block (C1) or ends the game (C9). | FR-013, US2 |
| C8 | **Rows & score.** After a lock that fills n rows (0–4, any rows, not only adjacent ones), those rows are removed. Every stack cell above a removed row moves down by the number of removed rows below it. Score += `100 × n²`, ClearedRows += n, Level = `1 + ClearedRows / 10`, StepInterval = `Scoring.StepIntervalFor(Level)`. | FR-014, FR-015, FR-016 |
| C9 | **Game over.** If the next block's spawn cells are not all free, Status = GameOver and Current = null. All input methods and `Advance` change nothing (return false) until `Restart()`. | FR-017, US4 |
| C10 | **Determinism.** Given the same shape sequence and the same calls at the same total elapsed times, the resulting state is identical, however `Advance` time is split across calls. Fall steps and hold-repeats are processed in time order. | FR-019 |
| C11 | **Speed table.** `StepIntervalFor`: L1 = 500 ms, decreases strictly by 45 ms per level, L10 = 95 ms, L ≥ 10 = 95 ms. `SoftDropInterval(x)` = x / 10. | FR-009, FR-016 |
| C12 | **Shapes.** `Shapes.All` has 7 kinds. Each rotation has 4 distinct cells joined edge to edge, inside the box. Rotating 4 times returns the original cells. No two kinds match under rotation. | FR-002 |
