namespace DropZone.Core.Audio;

public static class Pitch
{
    /// <summary>The frequency in Hz of a MIDI note number, with A4 (69) at 440 Hz.</summary>
    public static double Frequency(int midiNote) => 440.0 * Math.Pow(2.0, (midiNote - 69) / 12.0);
}
