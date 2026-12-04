namespace DropZone.Core;

/// <summary>
/// Deals the shapes in rounds (feature 007, contract C39): every round holds each shape once, in an order
/// shuffled afresh, so no shape comes often in a row or stays away long.
/// </summary>
public sealed class ShapeBag(Random random)
{
    private readonly Random _random = random ?? throw new ArgumentNullException(nameof(random));

    /// <summary>The shapes left in the round.</summary>
    private readonly List<ShapeKind> _remaining = new(Shapes.All.Count);

    public ShapeKind Draw()
    {
        if (_remaining.Count == 0)
        {
            Refill();
        }

        var shape = _remaining[^1];
        _remaining.RemoveAt(_remaining.Count - 1);
        return shape;
    }

    /// <summary>Drops the rest of the round: the next draw begins a new one.</summary>
    public void Reset() => _remaining.Clear();

    private void Refill()
    {
        _remaining.AddRange(Shapes.All);

        // Fisher–Yates: every order is equally likely.
        for (var i = _remaining.Count - 1; i > 0; i--)
        {
            var j = _random.Next(i + 1);
            (_remaining[i], _remaining[j]) = (_remaining[j], _remaining[i]);
        }
    }
}
