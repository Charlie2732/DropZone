namespace DropZone.Core.Audio;

/// <summary>
/// Decides when sound plays (research.md R6, data-model.md SoundDirector). The page reports what happened;
/// the director answers with <see cref="AudioCommand"/>s for the audio player. Pure: no clock, no browser.
/// </summary>
public sealed class SoundDirector
{
    /// <summary>Sound is on when a game opens (FR-019).</summary>
    public bool Muted { get; private set; }

    /// <summary>The player has pressed a key or clicked in the game at least once.</summary>
    public bool HasInteracted { get; private set; }

    /// <summary>Music is running (audibly or, while muted, silently).</summary>
    public bool MusicPlaying { get; private set; }

    /// <summary>A key press or click in the game. Only the first one matters: it starts the music (FR-012).</summary>
    public IReadOnlyList<AudioCommand> OnInteraction(bool gameOver)
    {
        if (HasInteracted)
        {
            return [];
        }

        HasInteracted = true;
        return gameOver ? [] : StartMusic();
    }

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
    /// available after the player has already interacted: commands sent before then were lost.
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
            commands.Add(new AudioCommand.StartMusic());
        }

        return commands;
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

    /// <summary>A new game: the music starts again from the beginning, once the player has interacted.</summary>
    public IReadOnlyList<AudioCommand> OnRestart()
    {
        if (!HasInteracted)
        {
            return [];
        }

        if (MusicPlaying)
        {
            return [new AudioCommand.StopMusic(), new AudioCommand.StartMusic()];
        }

        return StartMusic();
    }

    private AudioCommand[] StartMusic()
    {
        MusicPlaying = true;
        return [new AudioCommand.StartMusic()];
    }
}
