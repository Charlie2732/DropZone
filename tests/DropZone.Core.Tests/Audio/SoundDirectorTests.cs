using DropZone.Core;
using DropZone.Core.Audio;

namespace DropZone.Core.Tests.Audio;

/// <summary>Contract C20: when sound plays (data-model.md SoundDirector).</summary>
public class SoundDirectorTests
{
    private static readonly AudioCommand Start = new AudioCommand.StartMusic();
    private static readonly AudioCommand Stop = new AudioCommand.StopMusic();

    // --- Music (US2) ---

    [Fact]
    public void C20_a_new_director_has_not_heard_from_the_player()
    {
        var director = new SoundDirector();

        Assert.False(director.HasInteracted);
        Assert.False(director.MusicPlaying);
    }

    [Fact]
    public void C20_music_starts_on_the_first_interaction_only()
    {
        var director = new SoundDirector();

        Assert.Equal([Start], director.OnInteraction(gameOver: false));
        Assert.True(director.HasInteracted);
        Assert.True(director.MusicPlaying);
        Assert.Empty(director.OnInteraction(gameOver: false));
        Assert.Empty(director.OnInteraction(gameOver: false));
    }

    [Fact]
    public void C20_a_first_interaction_during_game_over_starts_nothing_but_counts()
    {
        var director = new SoundDirector();

        Assert.Empty(director.OnInteraction(gameOver: true));
        Assert.True(director.HasInteracted);
        Assert.False(director.MusicPlaying);
    }

    [Fact]
    public void C20_game_over_stops_playing_music()
    {
        var director = new SoundDirector();
        director.OnInteraction(gameOver: false);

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
    public void C20_restart_before_any_interaction_sends_nothing()
    {
        var director = new SoundDirector();

        Assert.Empty(director.OnRestart());
        Assert.False(director.MusicPlaying);
    }

    [Fact]
    public void C20_restart_while_playing_starts_the_music_again_from_the_beginning()
    {
        var director = new SoundDirector();
        director.OnInteraction(gameOver: false);

        Assert.Equal([Stop, Start], director.OnRestart());
        Assert.True(director.MusicPlaying);
    }

    [Fact]
    public void C20_restart_after_game_over_starts_the_music()
    {
        var director = new SoundDirector();
        director.OnInteraction(gameOver: false);
        director.OnGameOver();

        Assert.Equal([Start], director.OnRestart());
        Assert.True(director.MusicPlaying);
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

        Assert.Equal([Start], director.OnInteraction(gameOver: false));
        Assert.Equal([Stop, Start], director.OnRestart());
        Assert.True(director.Muted);
    }

    // --- Audio that becomes available late (the player pressed a key before it loaded) ---

    [Fact]
    public void C20_replay_of_a_fresh_director_sends_nothing()
    {
        Assert.Empty(new SoundDirector().Replay());
    }

    [Fact]
    public void C20_replay_restates_running_music_and_mute()
    {
        var director = new SoundDirector();
        director.OnInteraction(gameOver: false);
        director.ToggleMute();

        Assert.Equal([new AudioCommand.SetMuted(true), Start], director.Replay());
        Assert.Equal([new AudioCommand.SetMuted(true), Start], director.Replay()); // no state change
    }

    [Fact]
    public void C20_replay_after_game_over_does_not_start_music()
    {
        var director = new SoundDirector();
        director.OnInteraction(gameOver: false);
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
    public void C20_effects_play_before_the_first_interaction_once_audio_is_allowed()
    {
        // Effects do not depend on the music; the browser decides whether they can be heard yet.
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
        director.OnInteraction(gameOver: false);
        director.OnGameOver();

        Assert.Equal([new AudioCommand.SetMuted(true)], director.ToggleMute());
        Assert.Equal([Start], director.OnRestart());
        Assert.True(director.Muted);
    }
}
