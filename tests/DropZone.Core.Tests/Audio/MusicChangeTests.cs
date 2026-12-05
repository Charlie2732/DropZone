using DropZone.Core;
using DropZone.Core.Audio;
using static DropZone.Core.Tests.GameTestHelpers;

namespace DropZone.Core.Tests.Audio;

/// <summary>Contracts C68, C69 (feature 010): the music follows the level.</summary>
public class MusicChangeTests
{
    private static AudioCommand Start(int track) => new AudioCommand.StartMusic(track);

    private static SoundDirector Playing()
    {
        var director = new SoundDirector();
        director.OnGameStart();
        return director;
    }

    [Fact]
    public void C68_a_level_with_another_song_starts_it_once()
    {
        var director = Playing();

        Assert.Empty(director.OnLevel(2));
        Assert.Equal([Start(1)], director.OnLevel(3));
        Assert.Empty(director.OnLevel(3));
        Assert.Empty(director.OnLevel(4));
        Assert.Equal([Start(2)], director.OnLevel(5));
        Assert.Equal([Start(0)], director.OnLevel(7));
    }

    [Fact]
    public void C68_the_song_changes_also_while_sound_is_off()
    {
        var director = Playing();
        director.ToggleMute();

        Assert.Equal([Start(1)], director.OnLevel(3));
    }

    [Fact]
    public void C68_without_music_a_level_starts_nothing()
    {
        Assert.Empty(new SoundDirector().OnLevel(3));

        var over = Playing();
        over.OnGameOver();
        Assert.Empty(over.OnLevel(3));
    }

    [Fact]
    public void C68_a_new_game_goes_back_to_the_first_song()
    {
        var director = Playing();
        director.OnLevel(5);

        Assert.Equal([new AudioCommand.StopMusic(), Start(0)], director.OnRestart());
        Assert.Equal([Start(1)], director.OnLevel(3));

        director.OnGameOver();
        Assert.Equal([Start(0)], director.OnGameStart());
    }

    [Fact]
    public void C68_replay_restates_the_current_song()
    {
        var director = Playing();
        director.OnLevel(5);

        Assert.Equal([Start(2)], director.Replay());
    }

    [Fact]
    public void C69_the_session_changes_the_song_with_the_lock_that_raises_the_level()
    {
        var session = new GameSession(NewGame(ShapeKind.Square));
        session.AdvanceIntro(GameSession.SplashDuration + GameSession.TitleFadeDuration);
        session.Start();
        var changes = new List<(int Level, AudioCommand Command)>();

        // A square completes two rows at a time: ten locks are twenty rows.
        for (var locks = 0; locks < 10; locks++)
        {
            FillRow(session.Game.Stack, 19, 4, 5);
            FillRow(session.Game.Stack, 20, 4, 5);
            while (session.Game.Clearing is null)
            {
                var commands = session.Advance(session.Game.StepInterval).Commands;
                changes.AddRange(commands.OfType<AudioCommand.StartMusic>().Select(c => (session.Game.Level, (AudioCommand)c)));
                if (session.Game.Clearing is not null)
                {
                    Assert.Contains(new AudioCommand.PlayEffect(SoundEffect.RowsCleared), commands);
                }
            }

            FinishClear(session.Game);
        }

        Assert.Equal(20, session.Game.ClearedRows);
        Assert.Equal([(3, Start(1))], changes);
    }
}
