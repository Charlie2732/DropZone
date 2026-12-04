namespace DropZone.Core.Audio;

/// <summary>Mono audio samples in [-1, 1] (data-model.md, PcmBuffer).</summary>
public sealed class PcmBuffer
{
    public PcmBuffer(int sampleRate, float[] samples)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sampleRate);
        ArgumentNullException.ThrowIfNull(samples);

        for (var i = 0; i < samples.Length; i++)
        {
            if (!(samples[i] >= -1f && samples[i] <= 1f))
            {
                throw new ArgumentOutOfRangeException(nameof(samples), samples[i], $"Sample {i} is outside [-1, 1].");
            }
        }

        SampleRate = sampleRate;
        Samples = samples;
    }

    public int SampleRate { get; }

    public float[] Samples { get; }

    public TimeSpan Duration => TimeSpan.FromSeconds((double)Samples.Length / SampleRate);

    /// <summary>16-bit signed little-endian mono, 2 bytes per sample (contract C19).</summary>
    public byte[] ToPcm16() => ToPcm16(Samples);

    /// <inheritdoc cref="ToPcm16()"/>
    public static byte[] ToPcm16(float[] samples)
    {
        // Plain arithmetic instead of Math.Round/Math.Clamp calls: this runs for every sample of the music,
        // and calls are expensive under the WebAssembly interpreter (research.md R8).
        var bytes = new byte[samples.Length * 2];
        for (var i = 0; i < samples.Length; i++)
        {
            var s = samples[i];
            s = s > 1f ? 1f : s < -1f ? -1f : s;
            var value = (int)((s * 32767f) + (s < 0 ? -0.5f : 0.5f));
            bytes[2 * i] = (byte)value;
            bytes[(2 * i) + 1] = (byte)(value >> 8);
        }

        return bytes;
    }
}
