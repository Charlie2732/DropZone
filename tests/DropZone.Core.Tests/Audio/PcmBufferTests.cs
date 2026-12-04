using DropZone.Core.Audio;

namespace DropZone.Core.Tests.Audio;

/// <summary>Contract C19: PCM buffer and its 16-bit encoding.</summary>
public class PcmBufferTests
{
    [Fact]
    public void C19_ToPcm16_writes_two_little_endian_bytes_per_sample()
    {
        var buffer = new PcmBuffer(24_000, [1.0f, -1.0f, 0.0f, 0.5f]);

        var bytes = buffer.ToPcm16();

        Assert.Equal(8, bytes.Length);
        Assert.Equal(32767, BitConverter.ToInt16(bytes, 0));
        Assert.Equal(-32767, BitConverter.ToInt16(bytes, 2));
        Assert.Equal(0, BitConverter.ToInt16(bytes, 4));
        Assert.InRange(BitConverter.ToInt16(bytes, 6), (short)16383, (short)16384);
        Assert.Equal(0xFF, bytes[0]); // low byte first
        Assert.Equal(0x7F, bytes[1]);
    }

    [Fact]
    public void Duration_is_samples_divided_by_rate()
    {
        var buffer = new PcmBuffer(24_000, new float[36_000]);

        Assert.Equal(TimeSpan.FromSeconds(1.5), buffer.Duration);
        Assert.Equal(24_000, buffer.SampleRate);
    }

    [Theory]
    [InlineData(1.0001f)]
    [InlineData(-1.5f)]
    [InlineData(float.NaN)]
    public void Samples_outside_minus_one_to_one_are_rejected(float bad)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new PcmBuffer(24_000, [0f, bad]));
    }

    [Fact]
    public void Sample_rate_must_be_positive()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new PcmBuffer(0, [0f]));
    }
}
