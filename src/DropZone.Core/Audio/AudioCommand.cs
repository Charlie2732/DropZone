namespace DropZone.Core.Audio;

/// <summary>What the page should tell the audio player to do (research.md R6).</summary>
public abstract record AudioCommand
{
    private AudioCommand()
    {
    }

    /// <summary>Start a song of <see cref="Song.Playlist"/> from the beginning.</summary>
    public sealed record StartMusic(int Track = 0) : AudioCommand;

    public sealed record StopMusic : AudioCommand;

    /// <summary>Freeze all sound where it is (feature 004 FR-015).</summary>
    public sealed record PauseAudio : AudioCommand;

    /// <summary>Continue sound from where it was frozen.</summary>
    public sealed record ResumeAudio : AudioCommand;

    public sealed record PlayEffect(SoundEffect Effect) : AudioCommand;

    /// <summary>Turn all sound off or on.</summary>
    public sealed record SetMuted(bool Muted) : AudioCommand;
}
