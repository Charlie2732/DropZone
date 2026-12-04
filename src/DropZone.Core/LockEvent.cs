namespace DropZone.Core;

/// <summary>
/// A block locked into the stack (contract C13). <paramref name="RowsCleared"/> is 0–4: the rows that
/// lock removed, 0 when the block landed without clearing a row.
/// </summary>
public readonly record struct LockEvent(int RowsCleared);
