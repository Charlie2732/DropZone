using DropZone.Core;
using static DropZone.Core.Tests.GameTestHelpers;

namespace DropZone.Core.Tests;

/// <summary>Feature 007: how long a row clear's effect lives, and how often it may flash (C45).</summary>
public class RowClearTimelineTests
{
    private static RowClear OneRow() =>
        new([20], [.. Enumerable.Range(0, 11).Select(c => new ClearedCell(new GridPosition(c, 20), ShapeKind.Tee))]);

    private static FallingBlockGame Clearing(params ShapeKind[] shapes)
    {
        var game = NewGame(shapes.Length == 0 ? [ShapeKind.Square] : shapes);
        FillRow(game.Stack, 20, 4, 5);
        FallToRest(game);
        game.Advance(game.StepInterval);
        return game;
    }

    [Fact]
    public void C45_a_new_effect_starts_at_age_zero_with_two_flashes()
    {
        var timeline = new RowClearTimeline();
        var clear = OneRow();

        timeline.Add(clear);

        var effect = Assert.Single(timeline.Active);
        Assert.Same(clear, effect.Clear);
        Assert.Equal(TimeSpan.Zero, effect.Age);
        Assert.Equal(2, effect.Flashes);
    }

    [Fact]
    public void C45_age_moves_in_steps_and_advance_reports_each()
    {
        var timeline = new RowClearTimeline();
        timeline.Add(OneRow());

        Assert.False(timeline.Advance(Ms(49)));
        Assert.Equal(TimeSpan.Zero, timeline.Active[0].Age);
        Assert.True(timeline.Advance(Ms(1)));
        Assert.Equal(Ms(50), timeline.Active[0].Age);
        Assert.True(timeline.Advance(Ms(120)));
        Assert.Equal(Ms(150), timeline.Active[0].Age);
    }

    [Fact]
    public void C45_an_effect_ends_at_its_lifetime()
    {
        var timeline = new RowClearTimeline();
        timeline.Add(OneRow());

        timeline.Advance(RowClearTimeline.Lifetime - Ms(1));
        Assert.Single(timeline.Active);

        Assert.True(timeline.Advance(Ms(1)));
        Assert.Empty(timeline.Active);
        Assert.False(timeline.Advance(Ms(1000)));
        Assert.Equal(Ms(900), RowClearTimeline.Lifetime);
    }

    [Fact]
    public void C45_effects_age_independently_and_have_their_own_ids()
    {
        var timeline = new RowClearTimeline();
        timeline.Add(OneRow());
        timeline.Advance(Ms(400));
        timeline.Add(OneRow());
        timeline.Advance(Ms(100));

        Assert.Equal([Ms(500), Ms(100)], timeline.Active.Select(e => e.Age));
        Assert.NotEqual(timeline.Active[0].Id, timeline.Active[1].Id);

        timeline.Advance(Ms(400));

        Assert.Equal([Ms(500)], timeline.Active.Select(e => e.Age));
    }

    [Fact]
    public void C45_no_more_than_three_flashes_begin_within_a_second()
    {
        var timeline = new RowClearTimeline();

        timeline.Add(OneRow()); // flashes at 0 and 200
        timeline.Advance(Ms(300));
        timeline.Add(OneRow()); // one flash, at 300
        Assert.Equal(1, timeline.Active[^1].Flashes);
        timeline.Advance(Ms(300));
        timeline.Add(OneRow()); // none left
        Assert.Equal(0, timeline.Active[^1].Flashes);
        timeline.Advance(Ms(1100));
        timeline.Add(OneRow());

        Assert.Equal(2, timeline.Active[^1].Flashes);
    }

    [Fact]
    public void C45_clear_removes_effects_and_flash_history_but_never_reuses_an_id()
    {
        var timeline = new RowClearTimeline();
        timeline.Add(OneRow());
        var first = timeline.Active[0].Id;
        timeline.Add(OneRow());

        timeline.Clear();

        Assert.Empty(timeline.Active);
        timeline.Add(OneRow());
        Assert.Equal(2, timeline.Active[0].Flashes);
        Assert.True(timeline.Active[0].Id > first + 1);
    }

    [Fact]
    public void C45_a_clearing_lock_starts_an_effect_in_the_game()
    {
        var game = Clearing();

        var effect = Assert.Single(game.Effects);
        Assert.Same(game.Clearing, effect.Clear);
        Assert.Equal(TimeSpan.Zero, effect.Age);
    }

    [Fact]
    public void C45_the_effect_ages_with_the_game_and_is_frozen_by_pause()
    {
        var game = Clearing();
        Assert.True(game.Advance(Ms(100)));
        game.Pause();
        game.Advance(Ms(5000));

        Assert.Equal(Ms(100), game.Effects[0].Age);

        game.Resume();
        game.Advance(Ms(350));

        Assert.Equal(Ms(450), game.Effects[0].Age);
        Assert.Null(game.Clearing);
    }

    [Fact]
    public void C45_advance_reports_a_change_when_only_the_effect_changed()
    {
        var game = Clearing();
        game.Advance(FallingBlockGame.RowClearDelay);

        Assert.True(game.Advance(RowClearTimeline.Step));
    }

    [Fact]
    public void C45_the_effect_is_measured_from_the_lock_however_time_is_split()
    {
        var game = NewGame(ShapeKind.Square);
        FillRow(game.Stack, 20, 4, 5);
        FallToRest(game);

        game.Advance(game.StepInterval + Ms(420));

        Assert.Equal(Ms(400), game.Effects[0].Age);
    }

    [Fact]
    public void C45_the_effect_finishes_after_game_over()
    {
        var game = NewGame(ShapeKind.Square);
        FillRow(game.Stack, 20, 4, 5);
        FallToRest(game);
        game.Stack.Set(new GridPosition(5, 0), ShapeKind.Tee); // moves into a spawn cell
        game.Advance(game.StepInterval);
        FinishClear(game);
        Assert.True(game.IsGameOver);
        Assert.Single(game.Effects);

        Assert.True(game.Advance(RowClearTimeline.Lifetime));

        Assert.Empty(game.Effects);
    }
}
