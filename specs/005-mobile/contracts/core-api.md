# Contract: Core API (feature 005 additions)

Earlier guarantees (C1–C28) still hold.

```csharp
namespace DropZone.Core.Input;

public enum TouchButton { None, Left, Right, Down, Rotate, Start, Select }

public sealed class TouchController
{
    public const double PadWidth = 144;
    public const double PadHeight = 132;

    public TouchController(GameSession session);

    public static TouchButton HitPad(double x, double y);

    public TouchUpdate Press(long pointerId, TouchButton button);
    public TouchUpdate Move(long pointerId, TouchButton button);
    public TouchUpdate Release(long pointerId);
    public TouchUpdate ReleaseAll();

    public bool IsPressed(TouchButton button);
}

public readonly record struct TouchUpdate(bool Changed, IReadOnlyList<AudioCommand> Commands);
```

```csharp
// GameSession
public IReadOnlyList<AudioCommand> PressStart();
```

`Changed` is true when something visible changed: the game, the sound setting or which buttons
are pressed.

| Id | Guarantee |
|----|-----------|
| C29 | `HitPad` follows the zone table in [data-model.md](../data-model.md#pad-geometry). Edges: a zone includes its left and top edge, not its right and bottom. Outside the pad, NaN and infinity give `None`. |
| C30 | Pressing Left or Right moves once and holds, with the repeat of C5; Down soft drops while held; releasing ends it. Rotate turns once per press and does not repeat. Outside the game screen, movement does nothing. |
| C31 | `Move` between buttons releases the old action and presses the new one. `Move` to the same button changes nothing and does not restart the repeat delay. `Move` or `Release` of an unknown pointer does nothing. `Press` of an id already active first releases it. |
| C32 | Several pointers act independently. An action ends only when no pointer is on its button. The latest direction wins; releasing the other one leaves it held. `ReleaseAll` clears all pointers and touch-held actions. After pause or a new game, a pointer that has not changed button presses nothing again. `Move` never triggers Start, Select or Rotate. |
| C33 | `PressStart` pauses a running game and resumes a paused one with the sound of C27, starts a new game at game over with the sound of `Restart`, and does nothing on splash or title. A pointer on Start acts only on `Press`. |
