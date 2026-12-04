using DropZone.Core.Audio;

namespace DropZone.Core.Input;

/// <summary>
/// Turns fingers on the touch controller into the same game actions as the keys (feature 005, research.md R3).
/// Pure: the page reports pointer events and plays the returned commands.
/// </summary>
public sealed class TouchController(GameSession session)
{
    /// <summary>The directional pad's size in CSS pixels (data-model.md "Pad geometry").</summary>
    public const double PadWidth = 144;
    public const double PadHeight = 132;

    private const double ColumnWidth = PadWidth / 3;
    private const double RowHeight = PadHeight / 3;

    /// <summary>The button each active pointer is on now.</summary>
    private readonly Dictionary<long, TouchButton> _pointers = [];

    /// <summary>Contract C29: the button at a point measured from the pad's top-left corner.</summary>
    public static TouchButton HitPad(double x, double y)
    {
        // Written so that NaN fails the test too.
        if (!(x >= 0 && x < PadWidth && y >= RowHeight && y < PadHeight))
        {
            return TouchButton.None;
        }

        if (x < ColumnWidth)
        {
            return TouchButton.Left;
        }

        return x < 2 * ColumnWidth ? TouchButton.Down : TouchButton.Right;
    }

    public bool IsPressed(TouchButton button) => button != TouchButton.None && _pointers.ContainsValue(button);

    /// <summary>A finger touched down.</summary>
    public TouchUpdate Press(long pointerId, TouchButton button)
    {
        var released = Release(pointerId); // a browser that lost the lift of this id
        _pointers[pointerId] = button;

        var acted = Act(button);
        return new TouchUpdate(released.Changed || button != TouchButton.None || acted.Changed, acted.Commands);
    }

    /// <summary>A finger slid. Only the pad's directions follow it; A, START and SELECT need a new touch.</summary>
    public TouchUpdate Move(long pointerId, TouchButton button)
    {
        if (!_pointers.TryGetValue(pointerId, out var previous) || previous == button)
        {
            return TouchUpdate.Nothing;
        }

        _pointers[pointerId] = button;
        End(previous);

        if (button is TouchButton.Left or TouchButton.Right or TouchButton.Down)
        {
            Act(button);
        }

        return new TouchUpdate(true, []);
    }

    /// <summary>A finger lifted, or the browser took the touch away.</summary>
    public TouchUpdate Release(long pointerId)
    {
        if (!_pointers.Remove(pointerId, out var button))
        {
            return TouchUpdate.Nothing;
        }

        End(button);
        return new TouchUpdate(button != TouchButton.None, []);
    }

    /// <summary>Lets go of everything held by touch. Keyboard input is not affected.</summary>
    public TouchUpdate ReleaseAll()
    {
        var changed = false;
        foreach (var pointerId in _pointers.Keys.ToArray())
        {
            changed |= Release(pointerId).Changed;
        }

        return changed ? new TouchUpdate(true, []) : TouchUpdate.Nothing;
    }

    private TouchUpdate Act(TouchButton button)
    {
        if (session.Screen != Screen.Game)
        {
            return TouchUpdate.Nothing;
        }

        var changed = false;
        IReadOnlyList<AudioCommand> commands = [];
        switch (button)
        {
            case TouchButton.Left:
                changed = session.Game.PressHorizontal(HorizontalDirection.Left);
                break;
            case TouchButton.Right:
                changed = session.Game.PressHorizontal(HorizontalDirection.Right);
                break;
            case TouchButton.Down:
                session.Game.SetSoftDrop(true);
                break;
            case TouchButton.Rotate:
                changed = session.Game.Rotate();
                break;
            case TouchButton.Start:
                commands = session.PressStart();
                changed = commands.Count > 0;
                break;
            case TouchButton.Select:
                commands = session.ToggleMute();
                changed = true;
                break;
        }

        return new TouchUpdate(changed, commands);
    }

    /// <summary>Contract C32: a held action ends when no pointer is left on its button.</summary>
    private void End(TouchButton button)
    {
        if (IsPressed(button))
        {
            return;
        }

        switch (button)
        {
            case TouchButton.Left:
                session.Game.ReleaseHorizontal(HorizontalDirection.Left);
                break;
            case TouchButton.Right:
                session.Game.ReleaseHorizontal(HorizontalDirection.Right);
                break;
            case TouchButton.Down:
                session.Game.SetSoftDrop(false);
                break;
        }
    }
}

/// <summary>What a touch did.</summary>
/// <param name="Changed">Something visible changed: the game, the sound setting or the pressed buttons.</param>
/// <param name="Commands">What the audio player should do now.</param>
public readonly record struct TouchUpdate(bool Changed, IReadOnlyList<AudioCommand> Commands)
{
    public static TouchUpdate Nothing { get; } = new(false, []);
}
