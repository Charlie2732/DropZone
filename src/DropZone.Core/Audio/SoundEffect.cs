namespace DropZone.Core.Audio;

/// <summary>Short sounds tied to game events (FR-013, FR-014).</summary>
public enum SoundEffect
{
    /// <summary>A block locked without clearing a row.</summary>
    Landed,

    /// <summary>A block locked and cleared one or more rows.</summary>
    RowsCleared,
}
