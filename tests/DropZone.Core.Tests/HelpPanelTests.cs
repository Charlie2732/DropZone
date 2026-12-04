using DropZone.Core;
using DropZone.Core.Audio;
using static DropZone.Core.Tests.GameTestHelpers;

namespace DropZone.Core.Tests;

/// <summary>Contracts C51–C53 (feature 008): the home screen help panel and the pause that goes with it.</summary>
public class HelpPanelTests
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
        session.Advance(session.Game.StepInterval);
        return session;
    }

    private static GameSession AtGameOver()
    {
        var session = InGame();
        for (var i = 0; i < 1000 && !session.Game.IsGameOver; i++)
        {
            session.Advance(session.Game.StepInterval);
        }

        Assert.True(session.Game.IsGameOver);
        return session;
    }

    [Fact]
    public void C51_opening_pauses_a_running_game_and_closing_resumes_it()
    {
        var session = InGame();
        var before = Snapshot(session.Game);

        Assert.Equal([PauseAudio], session.OpenHelp());
        Assert.True(session.HelpOpen);
        Assert.True(session.Game.IsPaused);

        Assert.False(session.Advance(TimeSpan.FromMinutes(1)).Changed);

        Assert.Equal([ResumeAudio], session.CloseHelp());
        Assert.False(session.HelpOpen);
        Assert.Equal(before, Snapshot(session.Game));
    }

    [Fact]
    public void C51_it_works_again_the_next_time()
    {
        var session = InGame();
        session.OpenHelp();
        session.CloseHelp();

        Assert.Equal([PauseAudio], session.OpenHelp());
        Assert.Equal([ResumeAudio], session.CloseHelp());
        Assert.Equal(GameStatus.Running, session.Game.Status);
    }

    [Fact]
    public void C52_a_game_the_player_paused_stays_paused()
    {
        var session = InGame();
        session.OpenHelp();
        session.CloseHelp(); // an earlier visit must not be remembered
        session.TogglePause();

        Assert.Empty(session.OpenHelp());
        Assert.Empty(session.CloseHelp());
        Assert.True(session.Game.IsPaused);
    }

    [Fact]
    public void C52_on_the_title_only_the_panel_changes()
    {
        var session = OnTitle();

        Assert.Empty(session.OpenHelp());
        Assert.True(session.HelpOpen);
        Assert.Equal(Screen.Title, session.Screen);

        Assert.Empty(session.CloseHelp());
        Assert.False(session.HelpOpen);
        Assert.Equal(Screen.Title, session.Screen);
    }

    [Fact]
    public void C52_the_title_keeps_fading_in_behind_the_panel()
    {
        var session = new GameSession(NewGame());
        session.AdvanceIntro(GameSession.SplashDuration);
        session.OpenHelp();

        Assert.True(session.AdvanceIntro(GameSession.TitleFadeDuration));
        Assert.True(session.TitleReady);
    }

    [Fact]
    public void C52_at_game_over_only_the_panel_changes()
    {
        var session = AtGameOver();
        var before = Snapshot(session.Game);

        Assert.Empty(session.OpenHelp());
        Assert.True(session.HelpOpen);
        Assert.Empty(session.CloseHelp());
        Assert.Equal(before, Snapshot(session.Game));
    }

    [Fact]
    public void C52_there_is_no_panel_on_the_splash()
    {
        var session = new GameSession(NewGame());

        Assert.Empty(session.OpenHelp());
        Assert.False(session.HelpOpen);
    }

    [Fact]
    public void C52_opening_twice_or_closing_when_closed_does_nothing()
    {
        var session = InGame();

        Assert.Empty(session.CloseHelp());
        Assert.Equal(GameStatus.Running, session.Game.Status);

        session.OpenHelp();
        Assert.Empty(session.OpenHelp());
        Assert.Equal([ResumeAudio], session.CloseHelp());
        Assert.Empty(session.CloseHelp());
    }

    [Fact]
    public void C53_nothing_starts_restarts_or_resumes_behind_the_panel()
    {
        var session = InGame();
        session.OpenHelp();
        var before = Snapshot(session.Game);

        Assert.Empty(session.TogglePause());
        Assert.Empty(session.PressStart());
        Assert.Empty(session.Restart());
        Assert.Equal(before, Snapshot(session.Game));
        Assert.True(session.Game.IsPaused);
    }

    [Fact]
    public void C53_start_waits_for_the_panel_to_close_on_the_title()
    {
        var session = OnTitle();
        session.OpenHelp();

        Assert.Empty(session.Start());
        Assert.Equal(Screen.Title, session.Screen);

        session.CloseHelp();
        Assert.NotEmpty(session.Start());
        Assert.Equal(Screen.Game, session.Screen);
    }

    [Fact]
    public void C53_no_new_game_behind_the_panel_at_game_over()
    {
        var session = AtGameOver();
        session.OpenHelp();

        Assert.Empty(session.PressStart());
        Assert.Empty(session.Restart());
        Assert.True(session.Game.IsGameOver);
    }

    [Fact]
    public void C53_mute_still_works_and_keeps_its_setting()
    {
        var session = InGame();
        session.OpenHelp();

        Assert.Equal([new AudioCommand.SetMuted(true)], session.ToggleMute());
        session.CloseHelp();

        Assert.True(session.Muted);
    }
}
