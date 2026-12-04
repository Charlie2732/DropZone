using DropZone.Core;
using DropZone.Core.Audio;

namespace DropZone.Core.Tests.Audio;

/// <summary>Contract C20: when sound plays (data-model.md SoundDirector).</summary>
public class SoundDirectorTests
{
    private static readonly AudioCommand Start = new AudioCommand.StartMusic();
    private static readonly AudioCommand Stop = new AudioCommand.StopMusic();

    // --- Music (feature 004 C24: it starts with the game) ---

    [Fact]
    public void C24_a_new_director_plays_nothing()
    {
        Assert.False(new SoundDirector().MusicPlaying);
    }

    [Fact]
    public void C24_starting_a_game_starts_the_music()
    {
        var director = new SoundDirector();

        Assert.Equal([Start], director.OnGameStart());
        Assert.True(director.MusicPlaying);
    }

    [Fact]
    public void C20_game_over_stops_playing_music()
    {
        var director = new SoundDirector();
        director.OnGameStart();

        Assert.Equal([Stop], director.OnGameOver());
        Assert.False(director.MusicPlaying);
        Assert.Empty(director.OnGameOver());
    }

    [Fact]
    public void C20_game_over_without_music_sends_nothing()
    {
        Assert.Empty(new SoundDirector().OnGameOver());
    }

    [Fact]
    public void C24_restart_while_playing_starts_the_music_again_from_the_beginning()
    {
        var director = new SoundDirector();
        director.OnGameStart();

        Assert.Equal([Stop, Start], director.OnRestart());
        Assert.True(director.MusicPlaying);
    }

    [Fact]
    public void C24_restart_after_game_over_starts_the_music()
    {
        var director = new SoundDirector();
        director.OnGameStart();
        director.OnGameOver();

        Assert.Equal([Start], director.OnRestart());
        Assert.True(director.MusicPlaying);
    }

    // --- Pause (feature 004 C24) ---

    private static readonly AudioCommand PauseAudio = new AudioCommand.PauseAudio();
    private static readonly AudioCommand ResumeAudio = new AudioCommand.ResumeAudio();

    private static SoundDirector Playing()
    {
        var director = new SoundDirector();
        director.OnGameStart();
        return director;
    }

    [Fact]
    public void C24_pause_and_resume_each_send_one_command_when_they_apply()
    {
        var director = Playing();

        Assert.Empty(director.OnResume());
        Assert.Equal([PauseAudio], director.OnPause());
        Assert.True(director.Paused);
        Assert.Empty(director.OnPause());
        Assert.Equal([ResumeAudio], director.OnResume());
        Assert.False(director.Paused);
    }

    [Fact]
    public void C24_restart_while_paused_starts_over_and_resumes_audio()
    {
        var director = Playing();
        director.OnPause();

        Assert.Equal([Stop, Start, ResumeAudio], director.OnRestart());
        Assert.False(director.Paused);
    }

    [Fact]
    public void C24_muting_while_paused_never_resumes_audio()
    {
        var director = Playing();
        director.OnPause();

        Assert.Equal([new AudioCommand.SetMuted(true)], director.ToggleMute());
        Assert.Equal([new AudioCommand.SetMuted(false)], director.ToggleMute());
        Assert.True(director.Paused);
    }

    [Fact]
    public void C24_replay_restates_mute_music_and_pause_in_that_order()
    {
        var director = Playing();
        director.ToggleMute();
        director.OnPause();

        Assert.Equal([new AudioCommand.SetMuted(true), Start, PauseAudio], director.Replay());
    }

    // --- Mute (US3) ---

    [Fact]
    public void C20_sound_is_on_when_the_game_opens()
    {
        Assert.False(new SoundDirector().Muted);
    }

    [Fact]
    public void C20_toggling_sends_exactly_one_SetMuted()
    {
        var director = new SoundDirector();

        Assert.Equal([new AudioCommand.SetMuted(true)], director.ToggleMute());
        Assert.True(director.Muted);
        Assert.Equal([new AudioCommand.SetMuted(false)], director.ToggleMute());
        Assert.False(director.Muted);
    }

    [Fact]
    public void C20_muted_music_still_starts_silently_so_it_stays_in_time()
    {
        // spec edge case (I2 = A) and US3-2: the music runs under the mute.
        var director = new SoundDirector();
        director.ToggleMute();

        Assert.Equal([Start], director.OnGameStart());
        Assert.Equal([Stop, Start], director.OnRestart());
        Assert.True(director.Muted);
    }

    // --- Audio that becomes available late (the game was started before it loaded) ---

    [Fact]
    public void C20_replay_of_a_fresh_director_sends_nothing()
    {
        Assert.Empty(new SoundDirector().Replay());
    }

    [Fact]
    public void C20_replay_restates_running_music_and_mute()
    {
        var director = new SoundDirector();
        director.OnGameStart();
        director.ToggleMute();

        Assert.Equal([new AudioCommand.SetMuted(true), Start], director.Replay());
        Assert.Equal([new AudioCommand.SetMuted(true), Start], director.Replay()); // no state change
    }

    [Fact]
    public void C20_replay_after_game_over_does_not_start_music()
    {
        var director = new SoundDirector();
        director.OnGameStart();
        director.OnGameOver();

        Assert.Empty(director.Replay());
    }

    // --- Effects (US4) ---

    private static readonly AudioCommand Landed = new AudioCommand.PlayEffect(SoundEffect.Landed);
    private static readonly AudioCommand Cleared = new AudioCommand.PlayEffect(SoundEffect.RowsCleared);

    [Fact]
    public void C20_each_lock_plays_one_effect_in_order()
    {
        var director = new SoundDirector();

        Assert.Equal(
            [Landed, Cleared, Landed, Cleared],
            director.OnLocks([new LockEvent(0), new LockEvent(1), new LockEvent(0), new LockEvent(4)]));
    }

    [Fact]
    public void C20_no_locks_no_effects()
    {
        Assert.Empty(new SoundDirector().OnLocks([]));
    }

    [Fact]
    public void C20_effects_do_not_depend_on_the_music()
    {
        // The browser decides whether they can be heard yet.
        Assert.Equal([Landed], new SoundDirector().OnLocks([new LockEvent(0)]));
    }

    [Fact]
    public void C20_no_effects_while_muted()
    {
        var director = new SoundDirector();
        director.ToggleMute();

        Assert.Empty(director.OnLocks([new LockEvent(0), new LockEvent(2)]));

        director.ToggleMute();
        Assert.Equal([Cleared], director.OnLocks([new LockEvent(2)]));
    }

    [Fact]
    public void C20_toggling_works_after_game_over()
    {
        var director = new SoundDirector();
        director.OnGameStart();
        director.OnGameOver();

        Assert.Equal([new AudioCommand.SetMuted(true)], director.ToggleMute());
        Assert.Equal([Start], director.OnRestart());
        Assert.True(director.Muted);
    }
}
