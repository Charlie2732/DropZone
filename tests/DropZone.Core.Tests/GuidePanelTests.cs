using DropZone.Core;
using DropZone.Core.Audio;
using DropZone.Core.Input;
using static DropZone.Core.Tests.GameTestHelpers;

namespace DropZone.Core.Tests;

/// <summary>Contract C64 (feature 009): the gesture panel and the pause that goes with it.</summary>
public class GuidePanelTests
{
    private static readonly AudioCommand PauseAudio = new AudioCommand.PauseAudio();
    private static readonly AudioCommand ResumeAudio = new AudioCommand.ResumeAudio();

    private static GameSession OnTitle()
    {
        var session = new GameSession(NewGame());
        session.AdvanceIntro(GameSession.SplashDuration + GameSession.TitleFadeDuration);
        return session;
    }

    private static GameSession InGame()
    {
        var session = OnTitle();
        session.Start();
        return session;
    }

    [Fact]
    public void C64_the_game_stands_still_behind_the_panel_and_runs_when_it_closes()
    {
        var session = InGame();
        var before = Snapshot(session.Game);

        Assert.Equal([PauseAudio], session.OpenGuide());
        Assert.True(session.GuideOpen);
        Assert.False(session.Advance(TimeSpan.FromMinutes(1)).Changed);

        Assert.Equal([ResumeAudio], session.CloseGuide());
        Assert.False(session.GuideOpen);
        Assert.Equal(before, Snapshot(session.Game));
    }

    [Fact]
    public void C64_a_game_the_player_paused_stays_paused()
    {
        var session = InGame();
        session.TogglePause();

        Assert.Empty(session.OpenGuide());
        Assert.Empty(session.CloseGuide());
        Assert.True(session.Game.IsPaused);
    }

    [Fact]
    public void C64_there_is_no_panel_outside_the_game_screen()
    {
        var session = OnTitle();

        Assert.Empty(session.OpenGuide());
        Assert.False(session.GuideOpen);
    }

    [Fact]
    public void C64_opening_twice_or_closing_when_closed_does_nothing()
    {
        var session = InGame();
        Assert.Empty(session.CloseGuide());

        session.OpenGuide();
        Assert.Empty(session.OpenGuide());
        Assert.Equal([ResumeAudio], session.CloseGuide());
        Assert.Empty(session.CloseGuide());
    }

    [Fact]
    public void C64_nothing_else_acts_behind_the_panel()
    {
        var session = InGame();
        session.OpenGuide();
        var before = Snapshot(session.Game);
        var gestures = new GestureController(session);

        Assert.Empty(session.TogglePause());
        Assert.Empty(session.Restart());
        Assert.Empty(session.OpenHelp());
        Assert.False(session.HelpOpen);
        gestures.Press(1, 100, 300, Ms(0));
        Assert.False(gestures.Release(1, 100, 300, Ms(50)).Changed);
        Assert.Equal(before, Snapshot(session.Game));
        Assert.True(session.Game.IsPaused);
    }

    [Fact]
    public void C64_mute_still_works()
    {
        var session = InGame();
        session.OpenGuide();

        Assert.Equal([new AudioCommand.SetMuted(true)], session.ToggleMute());
    }
}
