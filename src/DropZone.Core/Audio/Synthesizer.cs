namespace DropZone.Core.Audio;

/// <summary>
/// Turns songs and effects into samples (research.md R2, R3, R5, R8). Deterministic: the same input always
/// gives the same samples.
/// </summary>
public static class Synthesizer
{
    public const int SampleRate = 24_000;

    private const int AttackSamples = SampleRate * 2 / 1000;   // 2 ms
    private const int ReleaseSamples = SampleRate * 4 / 1000;  // 4 ms

    /// <summary>Mix gains; they add up to 0.82, so the mix can never clip (research.md R3).</summary>
    private static double Gain(Voice voice) => voice switch
    {
        Voice.Pulse1 => 0.22,
        Voice.Pulse2 => 0.16,
        Voice.Triangle => 0.30,
        Voice.Noise => 0.14,
        _ => throw new ArgumentOutOfRangeException(nameof(voice), voice, null),
    };

    /// <summary>Noise clock rate (brightness), decay time constant and level per drum.</summary>
    private static (double ClockHz, double DecaySeconds, double Level) DrumSound(Drum drum) => drum switch
    {
        Drum.Kick => (1_000, 0.045, 1.0),
        Drum.Snare => (6_000, 0.070, 0.75),
        Drum.HiHat => (20_000, 0.018, 0.45),
        _ => throw new ArgumentOutOfRangeException(nameof(drum), drum, null),
    };

    /// <summary>Samples per sixteenth step. The tempo must give a whole number (research.md R2).</summary>
    /// <exception cref="ArgumentException">The tempo does not divide into whole samples.</exception>
    public static int SamplesPerStep(Song song)
    {
        ArgumentNullException.ThrowIfNull(song);
        var numerator = SampleRate * 60L;
        var denominator = (long)song.Tempo * song.StepsPerBeat;
        if (numerator % denominator != 0)
        {
            throw new ArgumentException($"{song.Tempo} BPM does not give a whole number of samples per step at {SampleRate} Hz.", nameof(song));
        }

        return (int)(numerator / denominator);
    }

    public static PcmBuffer RenderSong(Song song)
    {
        var renderer = new SongRenderer(song);
        var samples = new float[renderer.Remaining];
        renderer.Render(samples);
        return new PcmBuffer(SampleRate, samples);
    }

    /// <summary>
    /// Renders a sound effect (research.md R5, contract C18). Both effects are original and made with the
    /// music's own generators, so they share its character.
    /// </summary>
    public static PcmBuffer RenderEffect(SoundEffect effect) => effect switch
    {
        SoundEffect.Landed => RenderLanded(),
        SoundEffect.RowsCleared => RenderRowsCleared(),
        _ => throw new ArgumentOutOfRangeException(nameof(effect), effect, null),
    };

    /// <summary>
    /// 0.12 s: a 12.5 % pulse blip that drops from G4 to C3 over 60 ms, over a short low-rate noise thud.
    /// </summary>
    private static PcmBuffer RenderLanded()
    {
        const double length = 0.12;
        const double sweep = 0.060;
        var from = Pitch.Frequency(67); // G4
        var to = Pitch.Frequency(48);   // C3
        var noise = new Generators.Noise(seed: 7);
        var dutyFraction = Generators.DutyFraction(Duty.Eighth);

        var samples = new float[(int)(length * SampleRate)];
        var phase = 0.0;
        for (var i = 0; i < samples.Length; i++)
        {
            var t = (double)i / SampleRate;
            var frequency = t < sweep ? from * Math.Pow(to / from, t / sweep) : to;
            var blip = 0.45 * Math.Exp(-t / 0.06) * Generators.PulseAt(phase, dutyFraction);
            var thud = 0.30 * Math.Exp(-t / 0.025) * noise.Next(1_000, SampleRate);
            samples[i] = (float)(EffectEnvelope(i, samples.Length) * (blip + thud));

            phase += frequency / SampleRate;
            phase -= Math.Floor(phase);
        }

        return new PcmBuffer(SampleRate, samples);
    }

    /// <summary>
    /// 0.45 s: a rising 25 % pulse arpeggio C5–E♭5–G5–C6, 60 ms a note, then the C6 held and decaying,
    /// with a high-rate noise sparkle at the start.
    /// </summary>
    private static PcmBuffer RenderRowsCleared()
    {
        const double length = 0.45;
        const double noteLength = 0.060;
        int[] arpeggio = [72, 75, 79, 84]; // C5, E♭5, G5, C6
        var noise = new Generators.Noise(seed: 11);
        var dutyFraction = Generators.DutyFraction(Duty.Quarter);
        var held = arpeggio.Length * noteLength;

        var samples = new float[(int)(length * SampleRate)];
        var phase = 0.0;
        for (var i = 0; i < samples.Length; i++)
        {
            var t = (double)i / SampleRate;
            var note = Math.Min((int)(t / noteLength), arpeggio.Length - 1);
            var level = t < held ? 0.45 : 0.45 * Math.Exp(-(t - held) / 0.08);
            var tone = level * Generators.PulseAt(phase, dutyFraction);
            var sparkle = 0.20 * Math.Exp(-t / 0.04) * noise.Next(20_000, SampleRate);
            samples[i] = (float)(EffectEnvelope(i, samples.Length) * (tone + sparkle));

            phase += Pitch.Frequency(arpeggio[note]) / SampleRate;
            phase -= Math.Floor(phase);
        }

        return new PcmBuffer(SampleRate, samples);
    }

    /// <summary>The music's 2 ms fade-in and 4 ms fade-out, over a whole effect: no clicks at either end.</summary>
    private static double EffectEnvelope(int i, int length) =>
        Math.Min(1.0, (double)i / AttackSamples) * Math.Min(1.0, (double)(length - 1 - i) / ReleaseSamples);

    /// <summary>
    /// The same samples as <see cref="RenderSong"/>, in pieces, yielding to other work between pieces so the
    /// game keeps running while the music is prepared (research.md R8).
    /// </summary>
    public static async IAsyncEnumerable<float[]> RenderSongChunks(Song song, int chunkSamples = SampleRate)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(chunkSamples);
        var renderer = new SongRenderer(song);
        while (renderer.Remaining > 0)
        {
            var chunk = new float[Math.Min(chunkSamples, renderer.Remaining)];
            renderer.Render(chunk);
            yield return chunk;
            await Task.Yield();
        }
    }

    /// <summary>
    /// Renders a song from start to end, one sample after the other. Everything that is constant for a note
    /// (frequency, duty, decay rate, gain) is worked out once when the note starts; per sample only a phase
    /// and a decay value are stepped, which keeps rendering fast under the WebAssembly interpreter (R8).
    /// </summary>
    private sealed class SongRenderer
    {
        private readonly int _samplesPerStep;
        private readonly VoiceState[] _voices;
        private long _position;

        public SongRenderer(Song song)
        {
            _samplesPerStep = SamplesPerStep(song);
            _voices = [.. Enum.GetValues<Voice>().Select(voice =>
                new VoiceState([.. song.Notes.Where(n => n.Voice == voice).OrderBy(n => n.StartStep)]))];
            Remaining = song.LengthSteps * _samplesPerStep;
        }

        public int Remaining { get; private set; }

        public void Render(float[] destination)
        {
            if (destination.Length > Remaining)
            {
                throw new ArgumentException("More samples requested than remain.", nameof(destination));
            }

            var mix = new double[destination.Length];
            foreach (var voice in _voices)
            {
                voice.AddTo(mix, _position, _samplesPerStep);
            }

            for (var i = 0; i < mix.Length; i++)
            {
                destination[i] = (float)Math.Clamp(mix[i], -1.0, 1.0);
            }

            _position += destination.Length;
            Remaining -= destination.Length;
        }
    }

    /// <summary>One voice's position in its notes, and the running state of the note that is sounding.</summary>
    private sealed class VoiceState(NoteEvent[] notes)
    {
        private int _index;
        private bool _started;
        private Voice _voice;
        private long _start;
        private long _end;
        private double _level;          // note volume × voice gain
        private double _phase;          // cycles, in [0, 1)
        private double _phaseStep;      // cycles per sample
        private double _duty;
        private double _decay;          // running decay value
        private double _decayStep;      // multiplier per sample
        private double _clockHz;
        private Generators.Noise? _noise;

        /// <summary>Adds this voice's samples for <c>[from, from + mix.Length)</c> into <paramref name="mix"/>.</summary>
        public void AddTo(double[] mix, long from, int samplesPerStep)
        {
            var to = from + mix.Length;
            var n = from;
            while (n < to)
            {
                while (_index < notes.Length && (long)notes[_index].EndStep * samplesPerStep <= n)
                {
                    _index++;
                    _started = false;
                }

                if (_index >= notes.Length)
                {
                    return;
                }

                var note = notes[_index];
                if (!_started)
                {
                    var start = (long)note.StartStep * samplesPerStep;
                    if (n < start)
                    {
                        n = Math.Min(start, to);
                        continue;
                    }

                    Begin(note, samplesPerStep);
                }

                var segmentEnd = Math.Min(_end, to);
                AddSegment(mix, from, n, segmentEnd);
                n = segmentEnd;
            }
        }

        /// <summary>
        /// Tight per-voice loops: the note's kind is fixed for the whole segment, and the running state is
        /// kept in locals (much faster than fields under the WebAssembly interpreter).
        /// </summary>
        private void AddSegment(double[] mix, long from, long begin, long end)
        {
            var phase = _phase;
            var phaseStep = _phaseStep;
            var decay = _decay;
            var decayStep = _decayStep;
            var level = _level;
            var start = _start;
            var noteEnd = _end;
            var offset = (int)(begin - from);
            var count = (int)(end - begin);

            for (var i = 0; i < count; i++)
            {
                var k = begin + i;
                var envelope = level;
                var sinceStart = k - start;
                if (sinceStart < AttackSamples)
                {
                    envelope *= (double)sinceStart / AttackSamples;
                }

                var untilEnd = noteEnd - k;
                if (untilEnd < ReleaseSamples)
                {
                    envelope *= (double)untilEnd / ReleaseSamples;
                }

                double value;
                if (_voice == Voice.Noise)
                {
                    value = envelope * decay * _noise!.Next(_clockHz, SampleRate);
                }
                else if (_voice == Voice.Triangle)
                {
                    value = envelope * Generators.TriangleAt(phase);
                }
                else
                {
                    // A gentle decay from the start volume (to 60 %) gives the lead its "plucked" attack.
                    value = envelope * (0.6 + (0.4 * decay)) * (phase < _duty ? 1.0 : -1.0);
                }

                mix[offset + i] += value;

                phase += phaseStep;
                if (phase >= 1.0)
                {
                    phase -= 1.0;
                }

                decay *= decayStep;
            }

            _phase = phase;
            _decay = decay;
        }

        private void Begin(NoteEvent note, int samplesPerStep)
        {
            _started = true;
            _voice = note.Voice;
            _start = (long)note.StartStep * samplesPerStep;
            _end = (long)note.EndStep * samplesPerStep;
            _level = note.Volume * Gain(note.Voice);
            _phase = 0;
            _decay = 1;

            if (note.Voice == Voice.Noise)
            {
                var drum = DrumSound((Drum)note.Pitch);
                _level *= drum.Level;
                _clockHz = drum.ClockHz;
                _decayStep = Math.Exp(-1.0 / (drum.DecaySeconds * SampleRate));
                _noise = new Generators.Noise(seed: 1 + note.Pitch);
                return;
            }

            _phaseStep = Pitch.Frequency(note.Pitch) / SampleRate;
            _duty = note.Duty is { } duty ? Generators.DutyFraction(duty) : 0;
            _decayStep = Math.Exp(-6.0 / SampleRate);
        }
    }
}
