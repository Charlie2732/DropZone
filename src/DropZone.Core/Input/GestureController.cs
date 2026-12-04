using DropZone.Core.Audio;

namespace DropZone.Core.Input;

/// <summary>
/// Reads fingers on the phone's game screen as game actions (feature 009, research.md R2).
/// Pure: the page reports pointer events with their time and plays the returned commands.
/// </summary>
public sealed class GestureController(GameSession session)
{
    /// <summary>A finger that stays closer than this to where it landed has not moved. All sizes in CSS pixels.</summary>
    public const double Slop = 10;
    public const double SoftDropDistance = 24;
    public const double SoftDropReturn = 12;
    public const double DefaultCellWidth = 24;
    private const double SmallestCellWidth = 8;

    public static readonly TimeSpan TapLimit = TimeSpan.FromMilliseconds(300);

    private readonly Dictionary<long, Touch> _touches = [];

    /// <summary>The one pointer that may move the block and speed up its fall.</summary>
    private long? _steering;

    private double _cellWidth = DefaultCellWidth;

    /// <summary>How far a finger travels per column: a play area cell on screen.</summary>
    public double CellWidth
    {
        get => _cellWidth;
        set
        {
            if (double.IsFinite(value) && value >= SmallestCellWidth)
            {
                _cellWidth = value;
            }
        }
    }

    /// <summary>A finger touched down.</summary>
    public GestureUpdate Press(long pointerId, double x, double y, TimeSpan at)
    {
        var lost = Cancel(pointerId); // a browser that lost the lift of this id
        _touches[pointerId] = new Touch(PurposeNow(), x, y, at, session.Game.BlockNumber);
        return lost;
    }

    /// <summary>A finger slid.</summary>
    public GestureUpdate Move(long pointerId, double x, double y)
    {
        if (!_touches.TryGetValue(pointerId, out var touch))
        {
            return GestureUpdate.Nothing;
        }

        return new GestureUpdate(Track(pointerId, touch, x, y), []);
    }

    /// <summary>A finger lifted.</summary>
    public GestureUpdate Release(long pointerId, double x, double y, TimeSpan at)
    {
        if (!_touches.TryGetValue(pointerId, out var touch))
        {
            return GestureUpdate.Nothing;
        }

        var changed = Track(pointerId, touch, x, y); // a quick lift may be the first report of the travel
        changed |= Forget(pointerId, touch);

        if (touch.Moved || at - touch.StartedAt > TapLimit)
        {
            return new GestureUpdate(changed, []);
        }

        var tapped = Tap(touch.Purpose);
        return new GestureUpdate(changed || tapped.Changed, tapped.Commands);
    }

    /// <summary>The browser took the touch away: it does nothing more.</summary>
    public GestureUpdate Cancel(long pointerId) =>
        _touches.TryGetValue(pointerId, out var touch)
            ? new GestureUpdate(Forget(pointerId, touch), [])
            : GestureUpdate.Nothing;

    /// <summary>Forgets every touch. Keyboard input is not affected.</summary>
    public GestureUpdate ReleaseAll()
    {
        var changed = false;
        foreach (var pointerId in _touches.Keys.ToArray())
        {
            changed |= Cancel(pointerId).Changed;
        }

        return new GestureUpdate(changed, []);
    }

    private Purpose PurposeNow()
    {
        if (session.Screen != Screen.Game || session.PanelOpen)
        {
            return Purpose.None;
        }

        return session.Game.Status switch
        {
            GameStatus.Running => Purpose.Play,
            GameStatus.Paused => Purpose.Resume,
            _ => session.CanTapRestart ? Purpose.Restart : Purpose.None,
        };
    }

    /// <summary>Contracts C55, C61. The game may have moved on since the finger landed.</summary>
    private GestureUpdate Tap(Purpose purpose)
    {
        switch (purpose)
        {
            case Purpose.Play:
                return new GestureUpdate(session.Game.Rotate(), []);
            case Purpose.Resume when session.Game.IsPaused:
                var resumed = session.TogglePause();
                return new GestureUpdate(resumed.Count > 0, resumed);
            case Purpose.Restart when session.Game.IsGameOver:
                var restarted = session.Restart();
                return new GestureUpdate(restarted.Count > 0, restarted);
            default:
                return GestureUpdate.Nothing;
        }
    }

    /// <returns><c>true</c> if the game changed.</returns>
    private bool Track(long pointerId, Touch touch, double x, double y)
    {
        touch.Moved |= Math.Abs(x - touch.StartX) >= Slop || Math.Abs(y - touch.StartY) >= Slop;
        if (!touch.Moved || touch.Purpose != Purpose.Play)
        {
            return false;
        }

        _steering ??= pointerId;
        return _steering == pointerId && Steer(touch, x, y);
    }

    /// <summary>Contracts C56, C57, C59.</summary>
    private bool Steer(Touch touch, double x, double y)
    {
        var game = session.Game;

        // A new block, or the faster fall ended by a lock or a pause: only movement from here counts.
        if (touch.Block != game.BlockNumber || (touch.SoftDrop && !game.IsSoftDropping))
        {
            touch.Block = game.BlockNumber;
            touch.SoftDrop = false;
            (touch.AnchorX, touch.AnchorY) = (x, y);
            return false;
        }

        var changed = false;
        if (touch.SoftDrop)
        {
            touch.Lowest = Math.Max(touch.Lowest, y);
            if (y <= touch.Lowest - SoftDropReturn)
            {
                game.SetSoftDrop(false);
                touch.SoftDrop = false;
                touch.AnchorY = y;
                changed = true;
            }
        }

        var across = x - touch.AnchorX;
        var down = y - touch.AnchorY;

        if (Math.Abs(across) >= CellWidth && (touch.SoftDrop || Math.Abs(across) > Math.Abs(down)))
        {
            while (Math.Abs(x - touch.AnchorX) >= CellWidth)
            {
                var sign = Math.Sign(x - touch.AnchorX);
                if (!game.Move(sign < 0 ? HorizontalDirection.Left : HorizontalDirection.Right))
                {
                    touch.AnchorX = x; // blocked: turning back answers after one cell
                    break;
                }

                touch.AnchorX += sign * CellWidth;
                changed = true;
            }

            if (!touch.SoftDrop)
            {
                touch.AnchorY = y;
            }
        }
        else if (!touch.SoftDrop && down >= SoftDropDistance && down > Math.Abs(across) && game.Current is not null)
        {
            game.SetSoftDrop(true);
            if (game.IsSoftDropping)
            {
                touch.SoftDrop = true;
                touch.Lowest = y;
                touch.AnchorX = x;
                changed = true;
            }
        }

        return changed;
    }

    /// <returns><c>true</c> if a faster fall ended.</returns>
    private bool Forget(long pointerId, Touch touch)
    {
        _touches.Remove(pointerId);
        if (_steering == pointerId)
        {
            _steering = null;
        }

        if (!touch.SoftDrop || !session.Game.IsSoftDropping || touch.Block != session.Game.BlockNumber)
        {
            return false;
        }

        session.Game.SetSoftDrop(false);
        return true;
    }

    /// <summary>What a touch is for, fixed when the finger lands (data-model.md).</summary>
    private enum Purpose
    {
        None,
        Play,
        Resume,
        Restart,
    }

    private sealed class Touch(Purpose purpose, double x, double y, TimeSpan at, int block)
    {
        public Purpose Purpose { get; } = purpose;
        public double StartX { get; } = x;
        public double StartY { get; } = y;
        public TimeSpan StartedAt { get; } = at;
        public bool Moved { get; set; }
        public double AnchorX { get; set; } = x;
        public double AnchorY { get; set; } = y;
        public double Lowest { get; set; }
        public bool SoftDrop { get; set; }
        public int Block { get; set; } = block;
    }
}

/// <summary>What a gesture did.</summary>
/// <param name="Changed">Something visible changed.</param>
/// <param name="Commands">What the audio player should do now.</param>
public readonly record struct GestureUpdate(bool Changed, IReadOnlyList<AudioCommand> Commands)
{
    public static GestureUpdate Nothing { get; } = new(false, []);
}
