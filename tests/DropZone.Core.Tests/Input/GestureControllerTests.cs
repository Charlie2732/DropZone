using DropZone.Core;
using DropZone.Core.Audio;
using DropZone.Core.Input;
using static DropZone.Core.Tests.GameTestHelpers;

namespace DropZone.Core.Tests.Input;

/// <summary>Contracts C55–C61 (feature 009): what fingers on the game screen do.</summary>
public class GestureControllerTests
{
    private const double Cell = 20;

    private static GameSession InGame(FallingBlockGame? game = null)
    {
        var session = new GameSession(game ?? NewGame());
        session.AdvanceIntro(GameSession.SplashDuration + GameSession.TitleFadeDuration);
        session.Start();
        return session;
    }

    private static (GameSession Session, GestureController Gestures) Playing(FallingBlockGame? game = null)
    {
        var session = InGame(game);
        return (session, new GestureController(session) { CellWidth = Cell });
    }

    private static int Column(GameSession session) => session.Game.Current!.Value.Origin.Column;

    private static int Rotation(GameSession session) => session.Game.Current!.Value.Rotation;

    /// <summary>Locks the falling block and brings the next one.</summary>
    private static void NextBlock(GameSession session)
    {
        var block = session.Game.BlockNumber;
        while (session.Game.BlockNumber == block)
        {
            session.Advance(session.Game.StepInterval);
        }
    }

    // ---- C55: tap

    [Fact]
    public void C55_a_tap_rotates_once_when_the_finger_lifts()
    {
        var (session, gestures) = Playing();

        gestures.Press(1, 100, 300, Ms(0));
        Assert.Equal(0, Rotation(session));

        Assert.True(gestures.Release(1, 100, 300, Ms(80)).Changed);
        Assert.Equal(1, Rotation(session));
    }

    [Fact]
    public void C55_a_small_wobble_is_still_a_tap()
    {
        var (session, gestures) = Playing();
        var column = Column(session);

        gestures.Press(1, 100, 300, Ms(0));
        gestures.Move(1, 106, 305);
        gestures.Release(1, 105, 304, Ms(90));

        Assert.Equal(1, Rotation(session));
        Assert.Equal(column, Column(session));
    }

    [Theory]
    [InlineData(300, 1)]
    [InlineData(301, 0)]
    public void C55_a_finger_that_rests_long_does_not_rotate(int milliseconds, int rotation)
    {
        var (session, gestures) = Playing();

        gestures.Press(1, 100, 300, Ms(0));
        gestures.Release(1, 100, 300, Ms(milliseconds));

        Assert.Equal(rotation, Rotation(session));
    }

    [Fact]
    public void C55_a_touch_that_moved_and_came_back_does_not_rotate()
    {
        var (session, gestures) = Playing();

        gestures.Press(1, 100, 300, Ms(0));
        gestures.Move(1, 100 + Cell, 300);
        gestures.Move(1, 100, 300);
        gestures.Release(1, 100, 300, Ms(150));

        Assert.Equal(0, Rotation(session));
    }

    // ---- C56: sideways

    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public void C56_a_drag_moves_one_column_per_cell_width(int sign)
    {
        var (session, gestures) = Playing();
        var column = Column(session);

        gestures.Press(1, 100, 300, Ms(0));
        gestures.Move(1, 100 + sign * (Cell - 1), 300);
        Assert.Equal(column, Column(session));

        gestures.Move(1, 100 + sign * Cell, 300);
        Assert.Equal(column + sign, Column(session));

        gestures.Move(1, 100 + sign * 3 * Cell, 302);
        Assert.Equal(column + 3 * sign, Column(session));
    }

    [Fact]
    public void C56_the_block_follows_the_finger_back_and_does_not_repeat()
    {
        var (session, gestures) = Playing();
        var column = Column(session);

        gestures.Press(1, 100, 300, Ms(0));
        gestures.Move(1, 100 + 2 * Cell, 300);
        session.Advance(Ms(400));
        Assert.Equal(column + 2, Column(session));
        Assert.Null(session.Game.HeldDirection);

        gestures.Move(1, 100, 300);
        Assert.Equal(column, Column(session));
    }

    [Fact]
    public void C56_after_a_wall_turning_back_answers_after_one_cell()
    {
        var (session, gestures) = Playing();
        gestures.Press(1, 0, 300, Ms(0));
        gestures.Move(1, 30 * Cell, 300);
        var atWall = Column(session);

        gestures.Move(1, 29 * Cell, 300);

        Assert.Equal(atWall - 1, Column(session));
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(0)]
    [InlineData(7.9)]
    [InlineData(-20)]
    public void C56_a_cell_width_that_cannot_be_right_is_ignored(double width)
    {
        var session = InGame();
        var gestures = new GestureController(session);

        gestures.CellWidth = width;

        Assert.Equal(GestureController.DefaultCellWidth, gestures.CellWidth);
    }

    // ---- C57: faster fall

    [Fact]
    public void C57_dragging_down_and_holding_speeds_the_fall_until_the_lift()
    {
        var (session, gestures) = Playing();

        gestures.Press(1, 100, 300, Ms(0));
        gestures.Move(1, 100, 312);
        Assert.False(session.Game.IsSoftDropping);

        gestures.Move(1, 101, 324);
        Assert.True(session.Game.IsSoftDropping);

        gestures.Release(1, 101, 324, Ms(900));
        Assert.False(session.Game.IsSoftDropping);
        Assert.Equal(0, Rotation(session));
    }

    [Fact]
    public void C57_moving_back_up_ends_the_faster_fall()
    {
        var (session, gestures) = Playing();
        gestures.Press(1, 100, 300, Ms(0));
        gestures.Move(1, 100, 340);

        gestures.Move(1, 100, 329);
        Assert.True(session.Game.IsSoftDropping);

        gestures.Move(1, 100, 328);
        Assert.False(session.Game.IsSoftDropping);

        gestures.Move(1, 100, 352);
        Assert.True(session.Game.IsSoftDropping);
    }

    [Fact]
    public void C57_the_block_can_still_be_steered_while_it_falls_faster()
    {
        var (session, gestures) = Playing();
        var column = Column(session);
        gestures.Press(1, 100, 300, Ms(0));
        gestures.Move(1, 100, 340);

        gestures.Move(1, 100 + Cell, 342);

        Assert.Equal(column + 1, Column(session));
        Assert.True(session.Game.IsSoftDropping);
    }

    [Fact]
    public void C57_a_sideways_drag_that_sags_does_not_speed_the_fall()
    {
        var (session, gestures) = Playing();
        gestures.Press(1, 100, 300, Ms(0));

        for (var i = 1; i <= 5; i++)
        {
            gestures.Move(1, 100 + i * Cell, 300 + i * 10);
        }

        Assert.False(session.Game.IsSoftDropping);
    }

    // ---- C59: a new block during a touch

    [Fact]
    public void C59_a_new_block_gets_neither_faster_fall_nor_old_travel()
    {
        var (session, gestures) = Playing();
        gestures.Press(1, 100, 300, Ms(0));
        gestures.Move(1, 100, 340);
        NextBlock(session);
        var column = Column(session);
        Assert.False(session.Game.IsSoftDropping);

        gestures.Move(1, 100 + Cell, 341); // only re-anchors
        Assert.Equal(column, Column(session));
        Assert.False(session.Game.IsSoftDropping);

        gestures.Move(1, 100 + 2 * Cell, 341);
        Assert.Equal(column + 1, Column(session));
    }

    [Fact]
    public void C59_no_faster_fall_can_be_set_up_while_rows_are_clearing()
    {
        var (session, gestures) = Playing(NewGame(ShapeKind.Square));
        FillRow(session.Game.Stack, 20, 4, 5);
        while (session.Game.Clearing is null)
        {
            session.Advance(session.Game.StepInterval);
        }

        gestures.Press(1, 100, 300, Ms(0));
        gestures.Move(1, 100, 340);
        FinishClear(session.Game);

        Assert.False(session.Game.IsSoftDropping);
    }

    // ---- C60: several fingers, cancel

    [Fact]
    public void C60_a_second_finger_can_tap_while_the_first_drags()
    {
        var (session, gestures) = Playing();
        gestures.Press(1, 100, 300, Ms(0));
        gestures.Move(1, 100, 340);

        gestures.Press(2, 300, 500, Ms(300));
        gestures.Release(2, 300, 500, Ms(380));

        Assert.Equal(1, Rotation(session));
        Assert.True(session.Game.IsSoftDropping);
    }

    [Fact]
    public void C60_only_one_finger_steers()
    {
        var (session, gestures) = Playing();
        var column = Column(session);
        gestures.Press(1, 100, 300, Ms(0));
        gestures.Move(1, 100 + Cell, 300);

        gestures.Press(2, 200, 500, Ms(150));
        gestures.Move(2, 200 + 3 * Cell, 500);
        gestures.Release(2, 200 + 3 * Cell, 500, Ms(250));

        Assert.Equal(column + 1, Column(session));
        Assert.Equal(0, Rotation(session));
    }

    [Fact]
    public void C60_a_cancelled_touch_does_nothing_more()
    {
        var (session, gestures) = Playing();
        gestures.Press(1, 100, 300, Ms(0));
        gestures.Cancel(1);
        Assert.Equal(0, Rotation(session));

        gestures.Press(2, 100, 300, Ms(100));
        gestures.Move(2, 100, 340);
        Assert.True(gestures.Cancel(2).Changed);
        Assert.False(session.Game.IsSoftDropping);
        Assert.False(gestures.Release(2, 100, 340, Ms(320)).Changed);
    }

    [Fact]
    public void C60_release_all_forgets_every_touch()
    {
        var (session, gestures) = Playing();
        gestures.Press(1, 100, 300, Ms(0));
        gestures.Move(1, 100, 340);
        gestures.Press(2, 200, 300, Ms(310));

        gestures.ReleaseAll();

        Assert.False(session.Game.IsSoftDropping);
        Assert.False(gestures.Release(2, 200, 300, Ms(320)).Changed);
        Assert.Equal(0, Rotation(session));
    }

    [Fact]
    public void C60_a_move_without_a_touch_is_ignored()
    {
        var (session, gestures) = Playing();
        var before = Snapshot(session.Game);

        Assert.False(gestures.Move(9, 500, 500).Changed);
        Assert.Equal(before, Snapshot(session.Game));
    }

    // ---- C61: outside a running game

    [Fact]
    public void C61_touches_do_nothing_outside_the_game_screen()
    {
        var session = new GameSession(NewGame());
        var gestures = new GestureController(session);
        var before = Snapshot(session.Game);

        gestures.Press(1, 100, 300, Ms(0));
        gestures.Release(1, 100, 300, Ms(50));

        Assert.Equal(before, Snapshot(session.Game));
    }

    [Fact]
    public void C61_touches_do_nothing_behind_the_help_panel()
    {
        var (session, gestures) = Playing();
        session.OpenHelp();

        gestures.Press(1, 100, 300, Ms(0));
        var update = gestures.Release(1, 100, 300, Ms(50));

        Assert.False(update.Changed);
        Assert.True(session.Game.IsPaused);
    }

    // ---- C61: pause and game over

    /// <summary>A session that has just reached game over.</summary>
    private static (GameSession Session, GestureController Gestures) Over()
    {
        var (session, gestures) = Playing();
        for (var i = 0; i < 1000 && !session.Game.IsGameOver; i++)
        {
            session.Advance(session.Game.StepInterval);
        }

        Assert.True(session.Game.IsGameOver);
        return (session, gestures);
    }

    private static GestureUpdate Tap(GestureController gestures, int at = 0)
    {
        gestures.Press(1, 100, 300, Ms(at));
        return gestures.Release(1, 100, 300, Ms(at + 50));
    }

    [Fact]
    public void C61_a_tap_resumes_a_paused_game_without_rotating()
    {
        var (session, gestures) = Playing();
        session.TogglePause();

        var update = Tap(gestures);

        Assert.Equal([new AudioCommand.ResumeAudio()], update.Commands);
        Assert.True(update.Changed);
        Assert.False(session.Game.IsPaused);
        Assert.Equal(0, Rotation(session));
    }

    [Fact]
    public void C61_a_drag_while_paused_changes_nothing()
    {
        var (session, gestures) = Playing();
        session.TogglePause();
        var before = Snapshot(session.Game);

        gestures.Press(1, 100, 300, Ms(0));
        gestures.Move(1, 100 + 3 * Cell, 360);
        gestures.Release(1, 100 + 3 * Cell, 360, Ms(150));

        Assert.Equal(before, Snapshot(session.Game));
    }

    [Fact]
    public void C61_a_tap_that_began_before_the_pause_does_not_resume()
    {
        var (session, gestures) = Playing();
        gestures.Press(1, 100, 300, Ms(0));
        session.TogglePause();

        gestures.Release(1, 100, 300, Ms(80));

        Assert.True(session.Game.IsPaused);
    }

    [Fact]
    public void C61_a_tap_does_not_pause_a_game_resumed_meanwhile()
    {
        var (session, gestures) = Playing();
        session.TogglePause();
        gestures.Press(1, 100, 300, Ms(0));
        session.TogglePause();

        gestures.Release(1, 100, 300, Ms(80));

        Assert.False(session.Game.IsPaused);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(999, false)]
    [InlineData(1000, true)]
    public void C61_a_tap_restarts_only_after_the_lock(int milliseconds, bool restarts)
    {
        var (session, gestures) = Over();
        session.Advance(Ms(milliseconds));

        Tap(gestures);

        Assert.Equal(restarts, !session.Game.IsGameOver);
    }

    [Fact]
    public void C61_the_lock_counts_over_many_ticks_and_again_for_the_next_game()
    {
        var (session, gestures) = Over();
        for (var i = 0; i < 100; i++)
        {
            session.Advance(Ms(10));
        }

        Assert.True(session.CanTapRestart);
        var update = Tap(gestures);

        Assert.NotEmpty(update.Commands);
        Assert.False(session.CanTapRestart);

        for (var i = 0; i < 1000 && !session.Game.IsGameOver; i++)
        {
            session.Advance(session.Game.StepInterval);
        }

        Assert.False(session.CanTapRestart);
    }

    [Fact]
    public void C61_a_touch_begun_during_the_lock_or_before_the_end_does_not_restart()
    {
        var (session, gestures) = Playing();
        gestures.Press(7, 100, 300, Ms(0));
        for (var i = 0; i < 1000 && !session.Game.IsGameOver; i++)
        {
            session.Advance(session.Game.StepInterval);
        }

        gestures.Press(8, 100, 300, Ms(10));
        session.Advance(Ms(1500));
        gestures.Release(7, 100, 300, Ms(20));
        gestures.Release(8, 100, 300, Ms(30));

        Assert.True(session.Game.IsGameOver);
    }

    // ---- C58: no instant drop

    /// <summary>A finger that goes the given way in even steps, 16 ms apart, and lifts.</summary>
    private static GestureUpdate Swipe(GestureController gestures, double across, double down, int milliseconds)
    {
        gestures.Press(1, 100, 300, Ms(0));
        var steps = milliseconds / 16;
        for (var i = 1; i < steps; i++)
        {
            gestures.Move(1, 100 + across * i / steps, 300 + down * i / steps);
        }

        return gestures.Release(1, 100 + across, 300 + down, Ms(milliseconds));
    }

    [Theory]
    [InlineData(120, 96)]
    [InlineData(400, 80)]
    public void C58_a_quick_swipe_down_does_not_drop_the_block(int down, int milliseconds)
    {
        var (session, gestures) = Playing();
        var block = session.Game.BlockNumber;
        var before = Snapshot(session.Game);

        var update = Swipe(gestures, 0, down, milliseconds);

        Assert.Empty(update.Commands);
        Assert.Equal(block, session.Game.BlockNumber);
        Assert.Equal(before, Snapshot(session.Game));
    }

    [Fact]
    public void C58_a_flick_reported_only_at_the_lift_does_nothing()
    {
        var (session, gestures) = Playing();
        var before = Snapshot(session.Game);

        gestures.Press(1, 100, 300, Ms(0));
        gestures.Release(1, 100, 400, Ms(60));

        Assert.Equal(before, Snapshot(session.Game));
    }

    [Fact]
    public void C61_a_swipe_does_nothing_to_a_paused_game()
    {
        var (session, gestures) = Playing();
        session.TogglePause();
        var before = Snapshot(session.Game);

        Swipe(gestures, 0, 120, 96);

        Assert.Equal(before, Snapshot(session.Game));
    }
}
