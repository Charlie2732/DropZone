using DropZone.Core;
using DropZone.Core.Audio;
using DropZone.Core.Input;
using static DropZone.Core.Tests.GameTestHelpers;

namespace DropZone.Core.Tests.Input;

/// <summary>Contracts C29–C32 (feature 005): the directional pad, the buttons and several fingers.</summary>
public class TouchControllerTests
{
    private static (GameSession Session, TouchController Touch) InGame(params ShapeKind[] shapes)
    {
        var session = OnTitle(shapes);
        session.Start();
        return (session, new TouchController(session));
    }

    private static GameSession OnTitle(params ShapeKind[] shapes)
    {
        var session = new GameSession(NewGame(shapes));
        session.AdvanceIntro(GameSession.SplashDuration + GameSession.TitleFadeDuration);
        return session;
    }

    private static int X(GameSession session) => session.Game.Current!.Value.Origin.Column;

    [Theory]
    // Left column: middle and bottom rows.
    [InlineData(0, 44, TouchButton.Left)]
    [InlineData(47.9, 87.9, TouchButton.Left)]
    [InlineData(0, 131.9, TouchButton.Left)]
    // Middle column: middle and bottom rows.
    [InlineData(48, 44, TouchButton.Down)]
    [InlineData(72, 66, TouchButton.Down)]
    [InlineData(95.9, 131.9, TouchButton.Down)]
    // Right column: middle and bottom rows.
    [InlineData(96, 44, TouchButton.Right)]
    [InlineData(143.9, 131.9, TouchButton.Right)]
    // Top row.
    [InlineData(0, 0, TouchButton.None)]
    [InlineData(72, 43.9, TouchButton.None)]
    [InlineData(143.9, 0, TouchButton.None)]
    // Outside the pad; the right and bottom edges do not belong to it.
    [InlineData(-0.1, 66, TouchButton.None)]
    [InlineData(144, 66, TouchButton.None)]
    [InlineData(72, 132, TouchButton.None)]
    [InlineData(72, -5, TouchButton.None)]
    [InlineData(500, 500, TouchButton.None)]
    // Values no browser should send.
    [InlineData(double.NaN, 66, TouchButton.None)]
    [InlineData(66, double.NaN, TouchButton.None)]
    [InlineData(double.PositiveInfinity, 66, TouchButton.None)]
    [InlineData(66, double.NegativeInfinity, TouchButton.None)]
    public void C29_the_pad_maps_points_to_buttons(double x, double y, TouchButton expected) =>
        Assert.Equal(expected, TouchController.HitPad(x, y));

    [Theory]
    [InlineData(TouchButton.Left, -1)]
    [InlineData(TouchButton.Right, 1)]
    public void C30_a_direction_moves_once_then_repeats_while_held(TouchButton button, int step)
    {
        var (session, touch) = InGame();
        var start = X(session);

        var update = touch.Press(1, button);

        Assert.True(update.Changed);
        Assert.Empty(update.Commands);
        Assert.Equal(start + step, X(session));

        session.Game.Advance(FallingBlockGame.HorizontalRepeatDelay - Ms(1));
        Assert.Equal(start + step, X(session));
        session.Game.Advance(Ms(1));
        Assert.Equal(start + 2 * step, X(session));
        session.Game.Advance(FallingBlockGame.HorizontalRepeatInterval);
        Assert.Equal(start + 3 * step, X(session));

        touch.Release(1);
        session.Game.Advance(Ms(200));
        Assert.Equal(start + 3 * step, X(session));
        Assert.Null(session.Game.HeldDirection);
    }

    [Fact]
    public void C30_down_soft_drops_while_held()
    {
        var (session, touch) = InGame();

        touch.Press(1, TouchButton.Down);
        Assert.True(session.Game.IsSoftDropping);

        touch.Release(1);
        Assert.False(session.Game.IsSoftDropping);
    }

    [Fact]
    public void C30_rotate_turns_once_per_press_and_does_not_repeat()
    {
        var (session, touch) = InGame(ShapeKind.Tee);
        var rotation = session.Game.Current!.Value.Rotation;

        Assert.True(touch.Press(1, TouchButton.Rotate).Changed);
        var turned = session.Game.Current!.Value.Rotation;
        Assert.NotEqual(rotation, turned);

        session.Game.Advance(Ms(400));
        Assert.Equal(turned, session.Game.Current!.Value.Rotation);

        touch.Release(1);
        Assert.Equal(turned, session.Game.Current!.Value.Rotation);
    }

    [Theory]
    [InlineData(TouchButton.Left)]
    [InlineData(TouchButton.Right)]
    [InlineData(TouchButton.Down)]
    [InlineData(TouchButton.Rotate)]
    public void C30_nothing_moves_on_the_title(TouchButton button)
    {
        var session = OnTitle();
        var touch = new TouchController(session);
        var before = Snapshot(session.Game);

        var update = touch.Press(1, button);

        Assert.Empty(update.Commands);
        Assert.Equal(before, Snapshot(session.Game));
    }

    [Fact]
    public void C31_moving_to_another_pad_button_switches_the_action()
    {
        var (session, touch) = InGame();
        var start = X(session);
        touch.Press(1, TouchButton.Left);

        Assert.True(touch.Move(1, TouchButton.Right).Changed);

        Assert.Equal(start, X(session));
        Assert.Equal(HorizontalDirection.Right, session.Game.HeldDirection);
        Assert.False(touch.IsPressed(TouchButton.Left));
        Assert.True(touch.IsPressed(TouchButton.Right));

        touch.Move(1, TouchButton.Down);
        Assert.Null(session.Game.HeldDirection);
        Assert.True(session.Game.IsSoftDropping);
    }

    [Fact]
    public void C31_moving_within_a_button_changes_nothing_and_keeps_the_repeat_delay()
    {
        var (session, touch) = InGame();
        var start = X(session);
        touch.Press(1, TouchButton.Right);
        session.Game.Advance(Ms(100));

        var update = touch.Move(1, TouchButton.Right);

        Assert.False(update.Changed);
        session.Game.Advance(FallingBlockGame.HorizontalRepeatDelay - Ms(100));
        Assert.Equal(start + 2, X(session));
    }

    [Fact]
    public void C31_sliding_off_the_pad_releases_and_sliding_back_presses_again()
    {
        var (session, touch) = InGame();
        var start = X(session);
        touch.Press(1, TouchButton.Right);

        Assert.True(touch.Move(1, TouchButton.None).Changed);
        Assert.Null(session.Game.HeldDirection);
        Assert.False(touch.IsPressed(TouchButton.Right));

        touch.Move(1, TouchButton.Right);
        Assert.Equal(start + 2, X(session));
        Assert.Equal(HorizontalDirection.Right, session.Game.HeldDirection);
    }

    [Fact]
    public void C31_a_pointer_that_lands_on_no_button_can_slide_onto_one()
    {
        var (session, touch) = InGame();
        var start = X(session);

        Assert.False(touch.Press(1, TouchButton.None).Changed);
        touch.Move(1, TouchButton.Left);

        Assert.Equal(start - 1, X(session));
    }

    [Fact]
    public void C31_unknown_pointers_do_nothing()
    {
        var (session, touch) = InGame();
        var before = Snapshot(session.Game);

        Assert.False(touch.Move(7, TouchButton.Left).Changed);
        Assert.False(touch.Release(7).Changed);

        Assert.Equal(before, Snapshot(session.Game));
        Assert.False(touch.IsPressed(TouchButton.Left));
    }

    [Fact]
    public void C31_pressing_an_active_pointer_again_releases_it_first()
    {
        var (session, touch) = InGame();
        touch.Press(1, TouchButton.Down);

        touch.Press(1, TouchButton.Left);

        Assert.False(session.Game.IsSoftDropping);
        Assert.False(touch.IsPressed(TouchButton.Down));
        touch.Release(1);
        Assert.Null(session.Game.HeldDirection);
    }

    [Fact]
    public void C32_an_action_ends_when_the_last_pointer_leaves_its_button()
    {
        var (session, touch) = InGame();
        touch.Press(1, TouchButton.Down);
        touch.Press(2, TouchButton.Down);

        touch.Release(1);
        Assert.True(session.Game.IsSoftDropping);
        Assert.True(touch.IsPressed(TouchButton.Down));

        touch.Release(2);
        Assert.False(session.Game.IsSoftDropping);
        Assert.False(touch.IsPressed(TouchButton.Down));
    }

    [Fact]
    public void C32_the_latest_direction_wins_and_releasing_the_other_keeps_it()
    {
        var (session, touch) = InGame();
        touch.Press(1, TouchButton.Left);
        touch.Press(2, TouchButton.Right);

        touch.Release(1);
        Assert.Equal(HorizontalDirection.Right, session.Game.HeldDirection);

        touch.Release(2);
        Assert.Null(session.Game.HeldDirection);
    }

    [Fact]
    public void C32_releasing_the_latest_direction_does_not_bring_the_old_one_back()
    {
        var (session, touch) = InGame();
        touch.Press(1, TouchButton.Left);
        touch.Press(2, TouchButton.Right);

        touch.Release(2);

        Assert.Null(session.Game.HeldDirection);
    }

    [Fact]
    public void C32_rotating_leaves_a_held_direction_alone()
    {
        var (session, touch) = InGame(ShapeKind.Tee);
        touch.Press(1, TouchButton.Left);

        touch.Press(2, TouchButton.Rotate);
        touch.Release(2);

        Assert.Equal(HorizontalDirection.Left, session.Game.HeldDirection);
    }

    [Fact]
    public void C32_release_all_clears_every_pointer_and_action()
    {
        var (session, touch) = InGame();
        touch.Press(1, TouchButton.Right);
        touch.Press(2, TouchButton.Down);

        Assert.True(touch.ReleaseAll().Changed);

        Assert.Null(session.Game.HeldDirection);
        Assert.False(session.Game.IsSoftDropping);
        Assert.False(touch.IsPressed(TouchButton.Right));
        Assert.False(touch.IsPressed(TouchButton.Down));
        Assert.False(touch.ReleaseAll().Changed);
        Assert.False(touch.Release(1).Changed);
    }

    [Fact]
    public void C32_release_all_leaves_keyboard_input_alone()
    {
        var (session, touch) = InGame();
        session.Game.PressHorizontal(HorizontalDirection.Left);
        session.Game.SetSoftDrop(true);

        touch.ReleaseAll();

        Assert.Equal(HorizontalDirection.Left, session.Game.HeldDirection);
        Assert.True(session.Game.IsSoftDropping);
    }

    [Fact]
    public void C32_a_resting_pointer_presses_nothing_again_after_pause_or_a_new_game()
    {
        var (session, touch) = InGame();
        touch.Press(1, TouchButton.Right);

        session.TogglePause();
        session.TogglePause();
        touch.Move(1, TouchButton.Right);
        Assert.Null(session.Game.HeldDirection);

        session.Restart();
        var start = X(session);
        touch.Move(1, TouchButton.Right);
        Assert.Null(session.Game.HeldDirection);
        Assert.Equal(start, X(session));
    }

    [Fact]
    public void C32_moving_never_rotates()
    {
        var (session, touch) = InGame(ShapeKind.Tee);
        var rotation = session.Game.Current!.Value.Rotation;
        touch.Press(1, TouchButton.Left);

        touch.Move(1, TouchButton.Rotate);

        Assert.Equal(rotation, session.Game.Current!.Value.Rotation);
    }

    private static void PlayToGameOver(GameSession session)
    {
        for (var i = 0; i < 1000 && !session.Game.IsGameOver; i++)
        {
            session.Advance(session.Game.StepInterval);
        }

        Assert.True(session.Game.IsGameOver);
    }

    [Fact]
    public void C33_start_acts_on_press_only()
    {
        var (session, touch) = InGame();

        var update = touch.Press(1, TouchButton.Start);

        Assert.True(update.Changed);
        Assert.Equal([new AudioCommand.PauseAudio()], update.Commands);
        Assert.True(session.Game.IsPaused);
        Assert.Empty(touch.Move(1, TouchButton.None).Commands);
        Assert.Empty(touch.Release(1).Commands);
        Assert.True(session.Game.IsPaused);

        touch.Press(2, TouchButton.Left);
        Assert.Empty(touch.Move(2, TouchButton.Start).Commands);
        Assert.True(session.Game.IsPaused);
    }

    [Fact]
    public void C33_select_toggles_the_sound_on_each_press()
    {
        var (session, touch) = InGame();

        var off = touch.Press(1, TouchButton.Select);
        Assert.True(off.Changed);
        Assert.Equal([new AudioCommand.SetMuted(true)], off.Commands);
        Assert.True(session.Muted);
        Assert.Empty(touch.Release(1).Commands);

        var on = touch.Press(1, TouchButton.Select);
        Assert.Equal([new AudioCommand.SetMuted(false)], on.Commands);
        Assert.False(session.Muted);
    }

    [Fact]
    public void C33_a_start_touch_from_before_game_over_does_nothing_more()
    {
        var (session, touch) = InGame();
        touch.Press(1, TouchButton.Start);
        touch.Press(2, TouchButton.Start); // resumes; the first finger stays down
        PlayToGameOver(session);

        touch.Move(1, TouchButton.Start);
        touch.Release(1);
        touch.Release(2);

        Assert.True(session.Game.IsGameOver);
    }

    [Fact]
    public void C33_a_held_direction_does_not_carry_into_the_new_game()
    {
        var (session, touch) = InGame();
        touch.Press(1, TouchButton.Left);
        PlayToGameOver(session);

        touch.Press(2, TouchButton.Start);

        Assert.False(session.Game.IsGameOver);
        Assert.Null(session.Game.HeldDirection);
    }
}
