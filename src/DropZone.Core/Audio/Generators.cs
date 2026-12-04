namespace DropZone.Core.Audio;

/// <summary>
/// The waveforms of DropZone's 8-bit sound (research.md R3). Pure functions of time; every value is in [-1, 1].
/// </summary>
public static class Generators
{
    /// <summary>Square wave: +1 for the first <paramref name="duty"/> part of each period, then -1.</summary>
    public static double Pulse(double frequency, Duty duty, double t) =>
        PulseAt(Phase(frequency, t), DutyFraction(duty));

    /// <summary>Stepped triangle: 32 equal steps per period through 16 levels (15→0, then 0→15).</summary>
    public static double Triangle(double frequency, double t) => TriangleAt(Phase(frequency, t));

    /// <summary>The pulse wave at a phase in [0, 1). Used by the synthesizer's phase accumulators.</summary>
    internal static double PulseAt(double phase, double dutyFraction) => phase < dutyFraction ? 1.0 : -1.0;

    /// <summary>The stepped triangle at a phase in [0, 1).</summary>
    internal static double TriangleAt(double phase)
    {
        var step = Math.Min((int)(phase * 32.0), 31);
        var level = step < 16 ? 15 - step : step - 16;
        return (level / 7.5) - 1.0;
    }

    public static double DutyFraction(Duty duty) => duty switch
    {
        Duty.Eighth => 0.125,
        Duty.Quarter => 0.25,
        Duty.Half => 0.5,
        _ => throw new ArgumentOutOfRangeException(nameof(duty), duty, null),
    };

    private static double Phase(double frequency, double t)
    {
        var cycles = frequency * t;
        return cycles - Math.Floor(cycles);
    }

    /// <summary>
    /// 15-bit linear-feedback shift register. Each clock tick shifts the register once; the output is
    /// +1 when bit 0 is clear and -1 when it is set. The same seed always gives the same sequence.
    /// </summary>
    public sealed class Noise
    {
        private int _register;
        private double _ticks;

        public Noise(int seed = 1)
        {
            if (seed is <= 0 or > 0x7FFF)
            {
                throw new ArgumentOutOfRangeException(nameof(seed), seed, "Seed must be 1..32767.");
            }

            _register = seed;
        }

        /// <summary>Advances by one sample and returns the output.</summary>
        /// <param name="clockHz">How many times per second the register shifts: higher is brighter.</param>
        /// <param name="sampleRate">Samples per second.</param>
        public double Next(double clockHz, double sampleRate)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(clockHz);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sampleRate);

            _ticks += clockHz / sampleRate;
            while (_ticks >= 1.0)
            {
                _ticks -= 1.0;
                var feedback = (_register ^ (_register >> 1)) & 1;
                _register = (_register >> 1) | (feedback << 14);
            }

            return (_register & 1) == 0 ? 1.0 : -1.0;
        }
    }
}
