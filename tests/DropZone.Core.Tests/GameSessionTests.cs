using DropZone.Core;
using DropZone.Core.Audio;
using static DropZone.Core.Tests.GameTestHelpers;

namespace DropZone.Core.Tests;

/// <summary>Contracts C26–C28 (feature 004): screens, start, restart and the sound that follows.</summary>
public class GameSessionTests
{
    private static readonly AudioCommand StartMusic = new AudioCommand.StartMusic();
    private static readonly AudioCommand StopMusic = new AudioCommand.StopMusic();

    private static GameSession OnTitle(FallingBlockGame? game = null)
    {
        var session = new GameSession(game ?? NewGame());
        session.AdvanceIntro(GameSession.SplashDuration + GameSession.TitleFadeDuration);
        return session;
    }

    private static GameSession InGame(FallingBlockGame? game = null)
    {
        var session = OnTitle(game);
        session.Start();
        return session;
    }

    /// <summary>Lets blocks pile up until the game ends; returns every command sent on the way.</summary>
    private static List<AudioCommand> PlayToGameOver(GameSession session)
    {
        var commands = new List<AudioCommand>();
        for (var i = 0; i < 1000 && !session.Game.IsGameOver; i++)
        {
            commands.AddRange(session.Advance(session.Game.StepInterval).Commands);
        }

        Assert.True(session.Game.IsGameOver);
        return commands;
    }

    [Fact]
    public void C26_nothing_happens_to_the_game_on_the_title()
    {
        var session = OnTitle();
        var before = Snapshot(session.Game);

        var update = session.Advance(TimeSpan.FromMinutes(1));

        Assert.False(update.Changed);
        Assert.Empty(update.Commands);
        Assert.Equal(before, Snapshot(session.Game));
        Assert.Equal(Screen.Title, session.Screen);
    }

    [Fact]
    public void C27_restart_does_nothing_on_the_title()
    {
        var session = OnTitle();

        Assert.Empty(session.Restart());
        Assert.Equal(Screen.Title, session.Screen);
    }

    [Fact]
    public void C26_start_gives_a_new_running_game_with_music()
    {
        var game = NewGame();
        FillRow(game.Stack, 20, 0);
        var session = OnTitle(game);

        Assert.True(session.TitleReady);
        Assert.Equal([StartMusic], session.Start());

        Assert.Equal(Screen.Game, session.Screen);
        Assert.Equal(GameStatus.Running, session.Game.Status);
        Assert.Null(session.Game.Stack[1, 20]);
        Assert.Equal((0, 0, 1), (session.Game.Score, session.Game.ClearedRows, session.Game.Level));
    }

    [Fact]
    public void C26_a_second_start_does_nothing()
    {
        var session = InGame();
        session.Advance(session.Game.StepInterval);
        var before = Snapshot(session.Game);

        Assert.Empty(session.Start());
        Assert.Equal(before, Snapshot(session.Game));
    }

    [Fact]
    public void C28_mute_works_on_the_title_and_is_kept_into_the_game()
    {
        var session = OnTitle();

        Assert.Equal([new AudioCommand.SetMuted(true)], session.ToggleMute());
        session.Start();

        Assert.True(session.Muted);
        Assert.Equal([new AudioCommand.SetMuted(false)], session.ToggleMute());
    }

    [Fact]
    public void C28_time_moves_the_game_once_started()
    {
        var session = InGame();
        var before = Snapshot(session.Game);

        Assert.True(session.Advance(session.Game.StepInterval).Changed);
        Assert.NotEqual(before, Snapshot(session.Game));
    }

    [Fact]
    public void C28_each_lock_plays_an_effect_and_game_over_stops_the_music_once()
    {
        var session = InGame();

        var commands = PlayToGameOver(session);

        var effects = commands.OfType<AudioCommand.PlayEffect>().Count();
        Assert.True(effects > 1);
        Assert.Equal(StopMusic, commands[^1]);
        Assert.Single(commands, c => c == StopMusic);
        Assert.Equal(effects + 1, commands.Count);
        Assert.Empty(session.Advance(TimeSpan.FromSeconds(5)).Commands);
    }

    [Fact]
    public void C28_restart_after_game_over_starts_the_music_and_the_next_game_over_stops_it_again()
    {
        var session = InGame();
        PlayToGameOver(session);

        Assert.Equal([StartMusic], session.Restart());
        Assert.Equal(GameStatus.Running, session.Game.Status);
        Assert.Contains(StopMusic, PlayToGameOver(session));
    }

    [Fact]
    public void C28_replay_restates_the_sound_state()
    {
        var session = InGame();

        Assert.Equal([StartMusic], session.ReplaySound());
    }

    // --- Pause (C27) ---

    private static readonly AudioCommand PauseAudio = new AudioCommand.PauseAudio();
    private static readonly AudioCommand ResumeAudio = new AudioCommand.ResumeAudio();

    [Fact]
    public void C27_pause_does_nothing_on_the_title()
    {
        var session = OnTitle();

        Assert.Empty(session.TogglePause());
        Assert.Equal(GameStatus.Running, session.Game.Status);
    }

    [Fact]
    public void C27_pause_toggles_the_game_and_the_audio()
    {
        var session = InGame();

        Assert.Equal([PauseAudio], session.TogglePause());
        Assert.True(session.Game.IsPaused);
        Assert.Equal([ResumeAudio], session.TogglePause());
        Assert.False(session.Game.IsPaused);
    }

    [Fact]
    public void C27_nothing_advances_while_paused()
    {
        var session = InGame();
        session.TogglePause();
        var before = Snapshot(session.Game);

        var update = session.Advance(TimeSpan.FromMinutes(1));

        Assert.False(update.Changed);
        Assert.Empty(update.Commands);
        Assert.Equal(before, Snapshot(session.Game));
    }

    [Fact]
    public void C27_pause_does_nothing_at_game_over()
    {
        var session = InGame();
        PlayToGameOver(session);

        Assert.Empty(session.TogglePause());
        Assert.True(session.Game.IsGameOver);
    }

    [Fact]
    public void C27_restart_while_paused_gives_a_running_game_with_audio()
    {
        var session = InGame();
        session.TogglePause();

        Assert.Equal([StopMusic, StartMusic, ResumeAudio], session.Restart());
        Assert.Equal(GameStatus.Running, session.Game.Status);
    }

    // --- Splash and fade (C25) ---

    [Fact]
    public void C25_a_new_session_shows_the_splash()
    {
        var session = new GameSession();

        Assert.Equal(Screen.Splash, session.Screen);
        Assert.False(session.TitleReady);
        Assert.Equal(TimeSpan.FromSeconds(3), GameSession.SplashDuration);
        Assert.Equal(TimeSpan.FromSeconds(1), GameSession.TitleFadeDuration);
    }

    [Fact]
    public void C25_the_title_comes_after_3_seconds_and_is_ready_after_4()
    {
        var session = new GameSession();

        Assert.False(session.AdvanceIntro(Ms(2999)));
        Assert.Equal(Screen.Splash, session.Screen);

        Assert.True(session.AdvanceIntro(Ms(1)));
        Assert.Equal(Screen.Title, session.Screen);
        Assert.False(session.TitleReady);

        Assert.False(session.AdvanceIntro(Ms(999)));
        Assert.True(session.AdvanceIntro(Ms(1)));
        Assert.True(session.TitleReady);

        Assert.False(session.AdvanceIntro(TimeSpan.FromHours(1)));
        Assert.Equal(Screen.Title, session.Screen);
    }

    [Fact]
    public void C25_it_does_not_matter_how_the_time_is_split()
    {
        var once = new GameSession();
        once.AdvanceIntro(Ms(4000));

        var often = new GameSession();
        for (var i = 0; i < 200; i++)
        {
            often.AdvanceIntro(Ms(20));
        }

        Assert.Equal((once.Screen, once.TitleReady), (often.Screen, often.TitleReady));
        Assert.True(often.TitleReady);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2999)]
    [InlineData(3000)]
    [InlineData(3999)]
    public void C25_start_does_nothing_during_splash_and_fade(int milliseconds)
    {
        var session = new GameSession();
        session.AdvanceIntro(Ms(milliseconds));
        var screen = session.Screen;

        Assert.Empty(session.Start());
        Assert.Equal(screen, session.Screen);
    }

    [Fact]
    public void C25_intro_time_does_nothing_in_a_game()
    {
        var session = InGame();

        Assert.False(session.AdvanceIntro(TimeSpan.FromSeconds(10)));
        Assert.Equal(Screen.Game, session.Screen);
    }

    [Fact]
    public void C25_negative_time_is_rejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new GameSession().AdvanceIntro(Ms(-1)));
    }

    [Fact]
    public void C33_press_start_does_nothing_on_the_splash_or_title()
    {
        var splash = new GameSession(NewGame());
        Assert.Empty(splash.PressStart());
        Assert.Equal(Screen.Splash, splash.Screen);

        var title = OnTitle();
        Assert.Empty(title.PressStart());
        Assert.Equal(Screen.Title, title.Screen);
    }

    [Fact]
    public void C33_press_start_pauses_and_resumes()
    {
        var session = InGame();

        Assert.Equal([new AudioCommand.PauseAudio()], session.PressStart());
        Assert.True(session.Game.IsPaused);

        Assert.Equal([new AudioCommand.ResumeAudio()], session.PressStart());
        Assert.False(session.Game.IsPaused);
    }

    [Fact]
    public void C33_press_start_at_game_over_begins_a_new_game()
    {
        var session = InGame();
        PlayToGameOver(session);

        var commands = session.PressStart();

        Assert.Equal([StartMusic], commands);
        Assert.False(session.Game.IsGameOver);
        Assert.False(session.Game.IsPaused);
        Assert.Equal(0, session.Game.Score);
    }

    /// <summary>A session one fall step before a lock that fills the bottom row (007).</summary>
    private static GameSession AboutToClear()
    {
        var session = InGame(NewGame(ShapeKind.Square));
        FillRow(session.Game.Stack, 20, 4, 5);
        FallToRest(session.Game);
        return session;
    }

    [Fact]
    public void C41_the_row_clear_sound_comes_with_the_lock()
    {
        var session = AboutToClear();

        var update = session.Advance(session.Game.StepInterval);

        Assert.Equal([new AudioCommand.PlayEffect(SoundEffect.RowsCleared)], update.Commands);
        Assert.Empty(session.Advance(FallingBlockGame.RowClearDelay).Commands);
    }

    [Fact]
    public void C44_pause_sound_and_restart_work_during_the_stop()
    {
        var session = AboutToClear();
        session.Advance(session.Game.StepInterval);

        Assert.Equal([new AudioCommand.PauseAudio()], session.TogglePause());
        Assert.True(session.Game.IsPaused);
        Assert.Equal([new AudioCommand.SetMuted(true)], session.ToggleMute());
        session.TogglePause();
        Assert.NotNull(session.Game.Clearing);

        Assert.Contains(StartMusic, session.Restart());
        Assert.Null(session.Game.Clearing);
    }

    [Fact]
    public void C42_game_over_after_the_stop_stops_the_music_without_another_effect()
    {
        var session = AboutToClear();
        session.Game.Stack.Set(new GridPosition(5, 0), ShapeKind.Tee); // moves into a spawn cell
        session.Advance(session.Game.StepInterval);

        var update = session.Advance(FallingBlockGame.RowClearDelay);

        Assert.True(session.Game.IsGameOver);
        Assert.Equal([StopMusic], update.Commands);
    }
}
