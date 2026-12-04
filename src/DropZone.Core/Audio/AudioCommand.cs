namespace DropZone.Core.Audio;

/// <summary>What the page should tell the audio player to do (research.md R6).</summary>
public abstract record AudioCommand
{
    private AudioCommand()
    {
    }

    /// <summary>Start the music from the beginning.</summary>
    public sealed record StartMusic : AudioCommand;

    public sealed record StopMusic : AudioCommand;

    public sealed record PlayEffect(SoundEffect Effect) : AudioCommand;

    /// <summary>Turn all sound off or on.</summary>
    public sealed record SetMuted(bool Muted) : AudioCommand;
}
