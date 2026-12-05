namespace DropZone.Core.Audio;

/// <summary>
/// Decides when sound plays (research.md R6, data-model.md SoundDirector). The page reports what happened;
/// the director answers with <see cref="AudioCommand"/>s for the audio player. Pure: no clock, no browser.
/// </summary>
public sealed class SoundDirector
{
    /// <summary>Sound is on when a game opens (FR-019).</summary>
    public bool Muted { get; private set; }

    /// <summary>Music is running (audibly or, while muted, silently).</summary>
    public bool MusicPlaying { get; private set; }

    /// <summary>All sound is frozen because the player paused.</summary>
    public bool Paused { get; private set; }

    /// <summary>The song playing, or last played: a number in <see cref="Song.Playlist"/>.</summary>
    public int Track { get; private set; }

    /// <summary>Contract C68: the level's song takes over, if music plays and it is another one.</summary>
    public IReadOnlyList<AudioCommand> OnLevel(int level)
    {
        var track = Song.TrackForLevel(level);
        if (!MusicPlaying || track == Track)
        {
            return [];
        }

        Track = track;
        return [new AudioCommand.StartMusic(track)];
    }

    /// <summary>A game has been started from the title screen: the music begins (feature 004 FR-014).</summary>
    public IReadOnlyList<AudioCommand> OnGameStart() => StartMusic();

    /// <summary>
    /// Turns all sound off or on (FR-016, FR-017). Only the master volume changes: the music keeps running
    /// underneath, so it is still in time with the game when sound comes back (US3-2).
    /// </summary>
    public IReadOnlyList<AudioCommand> ToggleMute()
    {
        Muted = !Muted;
        return [new AudioCommand.SetMuted(Muted)];
    }

    /// <summary>
    /// One effect per lock, in order (FR-013, FR-014, US4-4): <see cref="SoundEffect.RowsCleared"/> once
    /// however many rows went, otherwise <see cref="SoundEffect.Landed"/>. Nothing while muted (US3-3).
    /// </summary>
    public IReadOnlyList<AudioCommand> OnLocks(IReadOnlyList<LockEvent> events)
    {
        if (Muted || events.Count == 0)
        {
            return [];
        }

        return [.. events.Select(e => new AudioCommand.PlayEffect(
            e.RowsCleared > 0 ? SoundEffect.RowsCleared : SoundEffect.Landed))];
    }

    /// <summary>
    /// The commands that bring a freshly loaded audio player to the current state. Used when audio becomes
    /// available after a game has already started: commands sent before then were lost.
    /// Changes nothing.
    /// </summary>
    public IReadOnlyList<AudioCommand> Replay()
    {
        var commands = new List<AudioCommand>();
        if (Muted)
        {
            commands.Add(new AudioCommand.SetMuted(true));
        }

        if (MusicPlaying)
        {
            commands.Add(new AudioCommand.StartMusic(Track));
        }

        if (Paused)
        {
            commands.Add(new AudioCommand.PauseAudio());
        }

        return commands;
    }

    public IReadOnlyList<AudioCommand> OnPause()
    {
        if (Paused)
        {
            return [];
        }

        Paused = true;
        return [new AudioCommand.PauseAudio()];
    }

    public IReadOnlyList<AudioCommand> OnResume()
    {
        if (!Paused)
        {
            return [];
        }

        Paused = false;
        return [new AudioCommand.ResumeAudio()];
    }

    public IReadOnlyList<AudioCommand> OnGameOver()
    {
        if (!MusicPlaying)
        {
            return [];
        }

        MusicPlaying = false;
        return [new AudioCommand.StopMusic()];
    }

    /// <summary>A restarted game: the music starts again from the beginning, and a pause ends.</summary>
    public IReadOnlyList<AudioCommand> OnRestart()
    {
        List<AudioCommand> commands = MusicPlaying ? [new AudioCommand.StopMusic()] : [];
        commands.AddRange(StartMusic());
        commands.AddRange(OnResume());
        return commands;
    }

    private AudioCommand[] StartMusic()
    {
        MusicPlaying = true;
        Track = 0; // every game begins with the first song
        return [new AudioCommand.StartMusic(Track)];
    }
}
