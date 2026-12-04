namespace DropZone.Core.Presentation;

/// <summary>
/// A square thrown off a cleared block (feature 007, data-model.md Particle). Positions are in cells from the
/// top left of the cells, speeds in cells per second.
/// </summary>
public readonly record struct Particle(double X, double Y, double VelocityX, double VelocityY, ShapeKind Shape);

/// <summary>What a row clear's effect shows at its age (contracts C46, C47, data-model.md timeline).</summary>
public static class RowClearAnimation
{
    private static readonly TimeSpan FlashLength = TimeSpan.FromMilliseconds(100);
    private static readonly TimeSpan SecondFlashAt = TimeSpan.FromMilliseconds(200);
    private static readonly TimeSpan FadeFrom = TimeSpan.FromMilliseconds(500);

    /// <summary>Sideways offsets in cells, one per <see cref="RowClearTimeline.Step"/> from the burst.</summary>
    private static readonly double[] Shake = [0.5, -0.4, 0.3, -0.2, 0.15, -0.1];

    private const int RowsForBoom = 4;

    private static TimeSpan BurstAt => FallingBlockGame.RowClearDelay;

    /// <summary>The cleared rows are lit.</summary>
    public static bool IsLit(ActiveClear effect) =>
        (effect.Flashes >= 1 && effect.Age < FlashLength) ||
        (effect.Flashes >= 2 && effect.Age >= SecondFlashAt && effect.Age < SecondFlashAt + FlashLength);

    /// <summary>For reduced motion: how solid the cleared rows are while they fade out.</summary>
    public static double RowOpacity(ActiveClear effect) => Math.Max(0, 1 - (effect.Age / BurstAt));

    /// <summary>Four particles per cleared cell, one from each quarter (research.md R6).</summary>
    public static IReadOnlyList<Particle> Particles(RowClear clear)
    {
        var middle = clear.Cells.Max(c => c.Position.Column) / 2.0;
        var particles = new List<Particle>(clear.Cells.Count * 4);

        foreach (var (position, shape) in clear.Cells)
        {
            for (var quarter = 0; quarter < 4; quarter++)
            {
                var (qx, qy) = (quarter % 2, quarter / 2);
                var vx = ((position.Column - middle) * 0.6) + (qx == 0 ? -2 : 2) +
                    (3 * Noise(position, quarter, 1)) - 1.5;
                var vy = -7 + (3 * qy) + (5 * Noise(position, quarter, 2)) - 2.5;

                particles.Add(new Particle(
                    position.Column + 0.125 + (0.5 * qx),
                    position.Row + 0.125 + (0.5 * qy),
                    Math.Clamp(vx, -8, 8),
                    Math.Clamp(vy, -10, 2),
                    shape));
            }
        }

        return particles;
    }

    /// <summary>Seconds since the rows burst, or <c>null</c> while they still blink.</summary>
    public static double? BurstSeconds(ActiveClear effect) =>
        effect.Age < BurstAt ? null : (effect.Age - BurstAt).TotalSeconds;

    public static double ParticleOpacity(ActiveClear effect) =>
        effect.Age <= FadeFrom
            ? 1
            : Math.Max(0, (RowClearTimeline.Lifetime - effect.Age) / (RowClearTimeline.Lifetime - FadeFrom));

    /// <summary>How far the play area is moved sideways, in cells; only four rows shake it.</summary>
    public static double ShakeOffset(ActiveClear effect)
    {
        if (!ShowsBoom(effect))
        {
            return 0;
        }

        var step = (effect.Age - BurstAt).Ticks / RowClearTimeline.Step.Ticks;
        return step < Shake.Length ? Shake[step] : 0;
    }

    /// <summary>"BOOM!" is over the play area: four rows, from the burst to the end.</summary>
    public static bool ShowsBoom(ActiveClear effect) =>
        effect.Clear.Rows.Count >= RowsForBoom && effect.Age >= BurstAt;

    /// <summary>A fixed value from 0 up to 1 that looks random but is the same on every redraw.</summary>
    private static double Noise(GridPosition position, int quarter, int salt)
    {
        unchecked
        {
            var h = (uint)((position.Column * 374761393) + (position.Row * 668265263) +
                (quarter * 1274126177) + (salt * 1103515245));
            h = (h ^ (h >> 13)) * 1274126177;
            return ((h ^ (h >> 16)) % 1000) / 1000.0;
        }
    }
}
