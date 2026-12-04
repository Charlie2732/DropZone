namespace DropZone.Core;

/// <summary>A row clear whose effect is showing (feature 007, data-model.md ActiveClear).</summary>
/// <param name="Id">Tells effects apart; never reused.</param>
/// <param name="Clear">What was cleared.</param>
/// <param name="Age">Time since the lock, in whole <see cref="RowClearTimeline.Step"/>s.</param>
/// <param name="Flashes">How many times the rows light up, 0–2.</param>
public sealed record ActiveClear(int Id, RowClear Clear, TimeSpan Age, int Flashes);

/// <summary>
/// The row-clear effects now showing and their age (contract C45, research.md R3, R5). Time is supplied by
/// the caller, so pausing the game pauses the effects.
/// </summary>
public sealed class RowClearTimeline
{
    public static readonly TimeSpan Step = TimeSpan.FromMilliseconds(50);
    public static readonly TimeSpan Lifetime = TimeSpan.FromMilliseconds(900);

    private const int MaxFlashes = 2;
    private const int MaxFlashesPerSecond = 3;
    private static readonly TimeSpan SecondFlashAt = TimeSpan.FromMilliseconds(200);
    private static readonly TimeSpan OneSecond = TimeSpan.FromSeconds(1);

    private readonly List<(ActiveClear Effect, TimeSpan Age)> _effects = [];

    /// <summary>When recent flashes begin, on <see cref="_now"/>'s scale; may lie just ahead.</summary>
    private readonly List<TimeSpan> _flashes = [];

    private TimeSpan _now;
    private int _lastId;

    /// <summary>Oldest first.</summary>
    public IReadOnlyList<ActiveClear> Active { get; private set; } = [];

    public void Add(RowClear clear)
    {
        _flashes.RemoveAll(start => start <= _now - OneSecond);
        var flashes = Math.Clamp(MaxFlashesPerSecond - _flashes.Count, 0, MaxFlashes);
        if (flashes > 0)
        {
            _flashes.Add(_now);
        }

        if (flashes > 1)
        {
            _flashes.Add(_now + SecondFlashAt);
        }

        _effects.Add((new ActiveClear(++_lastId, clear, TimeSpan.Zero, flashes), TimeSpan.Zero));
        Publish();
    }

    /// <returns><c>true</c> if an effect passed a step or ended.</returns>
    public bool Advance(TimeSpan elapsed)
    {
        _now += elapsed;

        var changed = false;
        for (var i = _effects.Count - 1; i >= 0; i--)
        {
            var (effect, age) = _effects[i];
            age += elapsed;
            if (age >= Lifetime)
            {
                _effects.RemoveAt(i);
                changed = true;
                continue;
            }

            var shown = TimeSpan.FromTicks(age.Ticks / Step.Ticks * Step.Ticks);
            changed |= shown != effect.Age;
            _effects[i] = (shown == effect.Age ? effect : effect with { Age = shown }, age);
        }

        if (changed)
        {
            Publish();
        }

        return changed;
    }

    public void Clear()
    {
        _effects.Clear();
        _flashes.Clear();
        Publish();
    }

    private void Publish() => Active = [.. _effects.Select(e => e.Effect)];
}
