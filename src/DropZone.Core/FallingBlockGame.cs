namespace DropZone.Core;

/// <summary>
/// Deterministic falling-block game. Time is supplied by the caller through <see cref="Advance"/>;
/// there is no clock inside. Fall steps and held-key repeats are processed in time order, so the
/// result does not depend on how elapsed time is split across calls (contract C10).
/// </summary>
public sealed class FallingBlockGame
{
    public static readonly TimeSpan HorizontalRepeatDelay = TimeSpan.FromMilliseconds(170);
    public static readonly TimeSpan HorizontalRepeatInterval = TimeSpan.FromMilliseconds(50);

    /// <summary>How long the game stands still while full rows blink (feature 007, contract C42).</summary>
    public static readonly TimeSpan RowClearDelay = TimeSpan.FromMilliseconds(300);

    private readonly Func<ShapeKind> _drawShape;

    /// <summary>The default shape source (007 contract C40); <c>null</c> when one was supplied.</summary>
    private readonly ShapeBag? _bag;

    /// <summary>Locks since the last <see cref="TakeLockEvents"/> (contract C13, research.md R6).</summary>
    private readonly List<LockEvent> _lockEvents = [];

    private readonly RowClearTimeline _effects = new();

    /// <summary>Time spent in the current stop; meaningful only while <see cref="Clearing"/> is set.</summary>
    private TimeSpan _sinceClear;

    /// <summary>Time accumulated toward the next fall step.</summary>
    private TimeSpan _sinceFall;

    /// <summary>Time left until the held direction repeats; meaningful only while a direction is held.</summary>
    private TimeSpan _untilRepeat;

    public FallingBlockGame(PlayArea? playArea = null, Func<ShapeKind>? nextShape = null)
    {
        PlayArea = playArea ?? new PlayArea();
        Stack = new BlockStack(PlayArea);
        if (nextShape is null)
        {
            _bag = new ShapeBag(Random.Shared);
            nextShape = _bag.Draw;
        }

        _drawShape = nextShape;
        Restart();
    }

    public PlayArea PlayArea { get; }

    public BlockStack Stack { get; }

    /// <summary>The falling block; <c>null</c> at game over and while <see cref="Clearing"/>.</summary>
    public FallingPiece? Current { get; private set; }

    /// <summary>
    /// Contract C41: the full rows of the last lock, still in the stack, until <see cref="RowClearDelay"/> has
    /// passed. <c>null</c> otherwise.
    /// </summary>
    public RowClear? Clearing { get; private set; }

    /// <summary>Contract C45: the row-clear effects now showing, oldest first.</summary>
    public IReadOnlyList<ActiveClear> Effects => _effects.Active;

    /// <summary>
    /// Contract C36: where <see cref="Current"/> comes to rest if it falls straight down from here.
    /// </summary>
    public FallingPiece? Landing
    {
        get
        {
            if (Current is not { } piece)
            {
                return null;
            }

            while (Stack.Fits(piece.Moved(0, 1)))
            {
                piece = piece.Moved(0, 1);
            }

            return piece;
        }
    }

    /// <summary>Contracts C34, C35: the shape that appears after the current one; <c>null</c> at game over.</summary>
    public ShapeKind? NextShape { get; private set; }

    /// <summary>Contract C62: rises by one for every block that appears, and is never reset.</summary>
    public int BlockNumber { get; private set; }

    public GameStatus Status { get; private set; }

    public bool IsGameOver => Status == GameStatus.GameOver;

    public bool IsPaused => Status == GameStatus.Paused;

    public int Score { get; private set; }

    public int ClearedRows { get; private set; }

    public int Level { get; private set; }

    public TimeSpan StepInterval { get; private set; }

    public bool IsSoftDropping { get; private set; }

    public HorizontalDirection? HeldDirection { get; private set; }

    private TimeSpan CurrentFallInterval =>
        IsSoftDropping ? Scoring.SoftDropInterval(StepInterval) : StepInterval;

    /// <summary>Moves time forward, running every fall step and held-key repeat that falls due.</summary>
    /// <returns><c>true</c> if anything visible changed.</returns>
    public bool Advance(TimeSpan elapsed)
    {
        if (elapsed < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(elapsed), elapsed, "Elapsed time cannot be negative.");
        }

        if (Status == GameStatus.Paused)
        {
            return false;
        }

        var changed = false;
        var remaining = elapsed;

        while (Status == GameStatus.Running)
        {
            if (Clearing is not null)
            {
                var left = RowClearDelay - _sinceClear;
                var step = remaining < left ? remaining : left;
                remaining -= step;
                _sinceClear += step;
                changed |= _effects.Advance(step);
                if (_sinceClear < RowClearDelay)
                {
                    break;
                }

                FinishClear();
                changed = true;
                continue;
            }

            var untilFall = CurrentFallInterval - _sinceFall;
            if (untilFall < TimeSpan.Zero)
            {
                untilFall = TimeSpan.Zero;
            }

            var repeatDue = HeldDirection is not null;
            var next = repeatDue && _untilRepeat < untilFall ? _untilRepeat : untilFall;

            if (next > remaining)
            {
                _sinceFall += remaining;
                if (repeatDue)
                {
                    _untilRepeat -= remaining;
                }

                changed |= _effects.Advance(remaining);
                break;
            }

            remaining -= next;
            _sinceFall += next;
            changed |= _effects.Advance(next); // before a lock below, so a new effect starts at age 0

            if (repeatDue)
            {
                _untilRepeat -= next;
                if (_untilRepeat <= TimeSpan.Zero)
                {
                    _untilRepeat += HorizontalRepeatInterval;
                    changed |= TryMove(HeldDirection!.Value);
                }
            }

            if (_sinceFall >= CurrentFallInterval)
            {
                _sinceFall = TimeSpan.Zero;
                changed |= FallStep();
            }
        }

        // Effects finish also when the game has ended.
        if (Status == GameStatus.GameOver)
        {
            changed |= _effects.Advance(remaining);
        }

        return changed;
    }

    /// <summary>
    /// Moves one column now and starts holding <paramref name="direction"/>. While rows are clearing there is
    /// no block: the direction is only held (contract C43).
    /// </summary>
    /// <returns><c>true</c> if the block moved.</returns>
    public bool PressHorizontal(HorizontalDirection direction)
    {
        if (Status != GameStatus.Running)
        {
            return false;
        }

        HeldDirection = direction;
        _untilRepeat = HorizontalRepeatDelay;
        return TryMove(direction);
    }

    /// <summary>Contract C62: moves one column without holding the direction (a dragging finger).</summary>
    /// <returns><c>true</c> if the block moved.</returns>
    public bool Move(HorizontalDirection direction) => Status == GameStatus.Running && TryMove(direction);

    public void ReleaseHorizontal(HorizontalDirection direction)
    {
        if (HeldDirection == direction)
        {
            HeldDirection = null;
        }
    }

    /// <summary>Turns the block a quarter clockwise if the result fits.</summary>
    public bool Rotate()
    {
        if (Status != GameStatus.Running || Current is not { } piece)
        {
            return false;
        }

        var rotated = piece.RotatedClockwise();
        if (!Stack.Fits(rotated))
        {
            return false;
        }

        Current = rotated;
        return true;
    }

    public void SetSoftDrop(bool on)
    {
        if (Status != GameStatus.Running)
        {
            return;
        }

        IsSoftDropping = on;
    }

    public void ReleaseAllInput()
    {
        HeldDirection = null;
        IsSoftDropping = false;
    }

    /// <summary>Contract C23: freezes a running game and lets go of held input. The fall timer is kept.</summary>
    /// <returns><c>true</c> if the status changed.</returns>
    public bool Pause()
    {
        if (Status != GameStatus.Running)
        {
            return false;
        }

        Status = GameStatus.Paused;
        ReleaseAllInput();
        return true;
    }

    /// <returns><c>true</c> if the status changed.</returns>
    public bool Resume()
    {
        if (Status != GameStatus.Paused)
        {
            return false;
        }

        Status = GameStatus.Running;
        return true;
    }

    /// <summary>
    /// Contract C13: the locks recorded since the last call, in order, one per locked block. Empties the list.
    /// </summary>
    public IReadOnlyList<LockEvent> TakeLockEvents()
    {
        if (_lockEvents.Count == 0)
        {
            return [];
        }

        LockEvent[] events = [.. _lockEvents];
        _lockEvents.Clear();
        return events;
    }

    /// <summary>Starts a new game, with a new round of shapes (007 contract C40).</summary>
    public void Restart()
    {
        _lockEvents.Clear();
        Clearing = null;
        _effects.Clear();
        _bag?.Reset();
        NextShape = null; // nothing chosen in the old game carries over
        Stack.Clear();
        Score = 0;
        ClearedRows = 0;
        Level = 1;
        StepInterval = Scoring.StepIntervalFor(Level);
        Status = GameStatus.Running;
        _sinceFall = TimeSpan.Zero;
        ReleaseAllInput();
        Spawn();
    }

    private bool TryMove(HorizontalDirection direction)
    {
        if (Current is not { } piece)
        {
            return false;
        }

        var moved = piece.Moved(direction == HorizontalDirection.Left ? -1 : 1, 0);
        if (!Stack.Fits(moved))
        {
            return false;
        }

        Current = moved;
        return true;
    }

    /// <returns><c>true</c> if anything changed.</returns>
    private bool FallStep()
    {
        if (Current is not { } piece)
        {
            return false;
        }

        var down = piece.Moved(0, 1);
        if (Stack.Fits(down))
        {
            Current = down;
            return true;
        }

        LockCurrent(piece);
        return true;
    }

    /// <summary>
    /// Contracts C7, C8, C41: lock, score full rows, update level and speed, turn soft drop off (held direction
    /// is kept). Then the next block spawns, after a stop if there are full rows to remove.
    /// </summary>
    private void LockCurrent(FallingPiece piece)
    {
        Stack.Lock(piece);

        var full = Stack.FullRows();
        var rows = full?.Rows.Count ?? 0;
        if (rows > 0)
        {
            Score += Scoring.PointsFor(rows);
            ClearedRows += rows;
            Level = Scoring.LevelFor(ClearedRows);
            StepInterval = Scoring.StepIntervalFor(Level);
        }

        _lockEvents.Add(new LockEvent(rows));
        IsSoftDropping = false;

        if (full is null)
        {
            Spawn();
            return;
        }

        Current = null;
        Clearing = full;
        _sinceClear = TimeSpan.Zero;
        _effects.Add(full);
    }

    /// <summary>Contract C42: the stop is over: remove the rows and bring the next block.</summary>
    private void FinishClear()
    {
        Stack.ClearFullRows();
        Clearing = null;
        _sinceFall = TimeSpan.Zero;
        Spawn();
    }

    /// <summary>
    /// Contract C1 spawn, or C9 game over when a spawn cell is taken. Takes the shape chosen ahead and
    /// chooses the one after it, so shapes appear in the order they are drawn (006 research.md R1).
    /// </summary>
    private void Spawn()
    {
        var shape = NextShape ?? _drawShape();
        var origin = new GridPosition((PlayArea.Columns - Shapes.BoxSize(shape)) / 2, 0);
        var piece = new FallingPiece(shape, 0, origin);

        if (!Stack.Fits(piece))
        {
            Current = null;
            NextShape = null;
            Status = GameStatus.GameOver;
            ReleaseAllInput();
            return;
        }

        Current = piece;
        BlockNumber++;
        NextShape = _drawShape();
    }
}
