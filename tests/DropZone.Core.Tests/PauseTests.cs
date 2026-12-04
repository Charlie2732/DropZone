using DropZone.Core;
using static DropZone.Core.Tests.GameTestHelpers;

namespace DropZone.Core.Tests;

/// <summary>Contract C23 (feature 004): a paused game does not change.</summary>
public class PauseTests
{
    [Fact]
    public void C23_pause_and_resume_report_whether_the_status_changed()
    {
        var game = NewGame();

        Assert.False(game.Resume());
        Assert.True(game.Pause());
        Assert.True(game.IsPaused);
        Assert.Equal(GameStatus.Paused, game.Status);
        Assert.False(game.Pause());
        Assert.True(game.Resume());
        Assert.False(game.IsPaused);
        Assert.Equal(GameStatus.Running, game.Status);
    }

    [Fact]
    public void C23_time_and_movement_input_change_nothing_while_paused()
    {
        var game = NewGame();
        game.Advance(game.StepInterval);
        game.Pause();
        var before = Snapshot(game);

        Assert.False(game.Advance(TimeSpan.FromMinutes(5)));
        Assert.False(game.PressHorizontal(HorizontalDirection.Left));
        Assert.False(game.Rotate());
        game.SetSoftDrop(true);

        Assert.Equal(before, Snapshot(game));
        Assert.Empty(game.TakeLockEvents());
    }

    [Fact]
    public void C23_pausing_releases_held_input()
    {
        var game = NewGame();
        game.PressHorizontal(HorizontalDirection.Left);
        game.SetSoftDrop(true);

        game.Pause();

        Assert.Null(game.HeldDirection);
        Assert.False(game.IsSoftDropping);
    }

    [Fact]
    public void C23_after_resume_the_next_step_comes_after_exactly_the_time_that_was_left()
    {
        var game = NewGame();
        var start = game.Current;
        game.Advance(game.StepInterval - Ms(100));
        game.Pause();
        game.Advance(TimeSpan.FromSeconds(30));
        game.Resume();

        game.Advance(Ms(99));
        Assert.Equal(start, game.Current);
        game.Advance(Ms(1));
        Assert.Equal(start!.Value.Moved(0, 1), game.Current);
    }

    [Fact]
    public void C23_a_finished_game_cannot_be_paused()
    {
        var game = NewGame();
        for (var i = 0; i < 1000 && !game.IsGameOver; i++)
        {
            game.Advance(game.StepInterval);
        }

        Assert.True(game.IsGameOver);
        Assert.False(game.Pause());
        Assert.False(game.Resume());
        Assert.True(game.IsGameOver);
    }

    [Fact]
    public void C23_restart_while_paused_gives_a_running_game()
    {
        var game = NewGame();
        game.Pause();

        game.Restart();

        Assert.Equal(GameStatus.Running, game.Status);
    }
}
