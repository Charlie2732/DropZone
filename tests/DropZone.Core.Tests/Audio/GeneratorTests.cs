using DropZone.Core.Audio;

namespace DropZone.Core.Tests.Audio;

/// <summary>Contract C14: the four sound generators, and note pitches.</summary>
public class GeneratorTests
{
    private const int Rate = 24_000;

    [Theory]
    [InlineData(69, 440.0)]
    [InlineData(57, 220.0)]
    [InlineData(60, 261.6256)]
    [InlineData(81, 880.0)]
    public void Pitch_follows_equal_temperament_from_A4_440(int midi, double hz)
    {
        Assert.Equal(hz, Pitch.Frequency(midi), 3);
    }

    [Theory]
    [InlineData(220.0)]
    [InlineData(440.0)]
    [InlineData(880.0)]
    public void C14_pulse_has_the_requested_frequency(double frequency)
    {
        var crossings = UpwardZeroCrossings(t => Generators.Pulse(frequency, Duty.Half, t), seconds: 1.0);

        Assert.InRange(crossings, frequency * 0.99, frequency * 1.01);
    }

    [Theory]
    [InlineData(Duty.Eighth, 0.125)]
    [InlineData(Duty.Quarter, 0.25)]
    [InlineData(Duty.Half, 0.5)]
    public void C14_pulse_has_the_requested_duty(Duty duty, double expected)
    {
        var high = 0;
        for (var i = 0; i < Rate; i++)
        {
            if (Generators.Pulse(440.0, duty, (double)i / Rate) > 0)
            {
                high++;
            }
        }

        Assert.InRange((double)high / Rate, expected - 0.01, expected + 0.01);
    }

    [Fact]
    public void C14_pulse_values_are_plus_or_minus_one()
    {
        for (var i = 0; i < 2_000; i++)
        {
            var v = Generators.Pulse(330.0, Duty.Quarter, (double)i / Rate);
            Assert.True(v is 1.0 or -1.0, $"Pulse value {v} at sample {i}");
        }
    }

    [Fact]
    public void C14_triangle_steps_32_times_per_period_through_16_levels()
    {
        // Sample the middle of each 1/32 of a 1 Hz period: 15→0, then 0→15.
        var levels = Enumerable.Range(0, 32)
            .Select(k => Generators.Triangle(1.0, (k + 0.5) / 32.0))
            .Select(v => (int)Math.Round((v + 1.0) * 7.5))
            .ToArray();

        int[] expected = [.. Enumerable.Range(0, 16).Select(i => 15 - i), .. Enumerable.Range(0, 16)];
        Assert.Equal(expected, levels);
    }

    [Fact]
    public void C14_triangle_takes_exactly_16_distinct_values()
    {
        var values = Enumerable.Range(0, 10_000)
            .Select(i => Generators.Triangle(1.0, i / 10_000.0))
            .Distinct()
            .ToList();

        Assert.Equal(16, values.Count);
        Assert.All(values, v => Assert.InRange(v, -1.0, 1.0));
        Assert.Contains(1.0, values);
        Assert.Contains(-1.0, values);
    }

    [Theory]
    [InlineData(55.0)]
    [InlineData(110.0)]
    [InlineData(220.0)]
    public void C14_triangle_has_the_requested_frequency(double frequency)
    {
        var crossings = UpwardZeroCrossings(t => Generators.Triangle(frequency, t), seconds: 1.0);

        Assert.InRange(crossings, frequency * 0.99, frequency * 1.01);
    }

    [Fact]
    public void C14_noise_with_the_same_seed_gives_the_same_sequence()
    {
        var a = new Generators.Noise(seed: 7);
        var b = new Generators.Noise(seed: 7);

        for (var i = 0; i < 10_000; i++)
        {
            Assert.Equal(a.Next(8_000, Rate), b.Next(8_000, Rate));
        }
    }

    [Fact]
    public void C14_noise_with_different_seeds_differs()
    {
        var a = new Generators.Noise(seed: 1);
        var b = new Generators.Noise(seed: 2);

        var same = Enumerable.Range(0, 10_000).Count(_ => a.Next(12_000, Rate) == b.Next(12_000, Rate));

        Assert.True(same < 9_000, $"{same} of 10000 values were equal");
    }

    [Fact]
    public void C14_noise_values_are_plus_or_minus_one_and_both_occur()
    {
        var noise = new Generators.Noise();
        var values = Enumerable.Range(0, 10_000).Select(_ => noise.Next(12_000, Rate)).ToList();

        Assert.All(values, v => Assert.True(v is 1.0 or -1.0));
        Assert.Contains(1.0, values);
        Assert.Contains(-1.0, values);
    }

    [Fact]
    public void Noise_rejects_a_zero_seed()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Generators.Noise(seed: 0));
    }

    private static int UpwardZeroCrossings(Func<double, double> wave, double seconds)
    {
        var count = 0;
        var previous = wave(0);
        var samples = (int)(seconds * Rate);
        for (var i = 1; i < samples; i++)
        {
            var current = wave((double)i / Rate);
            if (previous <= 0 && current > 0)
            {
                count++;
            }

            previous = current;
        }

        return count;
    }
}
