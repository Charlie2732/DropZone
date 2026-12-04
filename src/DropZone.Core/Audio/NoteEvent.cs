namespace DropZone.Core.Audio;

/// <summary>One note (or drum hit) in a song, measured in sixteenth-note steps (data-model.md NoteEvent).</summary>
public readonly record struct NoteEvent
{
    public const int LowestPitch = 36;   // C2
    public const int HighestPitch = 96;  // C7

    public NoteEvent(Voice voice, int startStep, int lengthSteps, int pitch, double volume, Duty? duty)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(startStep);
        ArgumentOutOfRangeException.ThrowIfLessThan(lengthSteps, 1);
        if (!(volume > 0 && volume <= 1))
        {
            throw new ArgumentOutOfRangeException(nameof(volume), volume, "Volume must be in (0, 1].");
        }

        if (voice == Voice.Noise)
        {
            if (!Enum.IsDefined((Drum)pitch))
            {
                throw new ArgumentOutOfRangeException(nameof(pitch), pitch, "A noise note's pitch must be a Drum.");
            }
        }
        else if (pitch is < LowestPitch or > HighestPitch)
        {
            throw new ArgumentOutOfRangeException(nameof(pitch), pitch, $"Pitch must be MIDI {LowestPitch}–{HighestPitch}.");
        }

        var isPulse = voice is Voice.Pulse1 or Voice.Pulse2;
        if (isPulse != duty.HasValue)
        {
            throw new ArgumentException(isPulse ? "Pulse notes need a duty." : "Only pulse notes have a duty.", nameof(duty));
        }

        Voice = voice;
        StartStep = startStep;
        LengthSteps = lengthSteps;
        Pitch = pitch;
        Volume = volume;
        Duty = duty;
    }

    public Voice Voice { get; }

    public int StartStep { get; }

    public int LengthSteps { get; }

    /// <summary>MIDI note number, or <c>(int)Drum</c> on the noise voice.</summary>
    public int Pitch { get; }

    public double Volume { get; }

    public Duty? Duty { get; }

    public int EndStep => StartStep + LengthSteps;
}
