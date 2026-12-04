using DropZone.Core;

namespace DropZone.Web.Components;

/// <summary>The CSS class that gives a shape its colors (Pages/Game.razor.css).</summary>
public static class ShapeStyle
{
    public static string Class(ShapeKind kind) => kind switch
    {
        ShapeKind.Line => "shape-line",
        ShapeKind.Square => "shape-square",
        ShapeKind.Tee => "shape-tee",
        ShapeKind.LeftHook => "shape-left-hook",
        ShapeKind.RightHook => "shape-right-hook",
        ShapeKind.LeftStep => "shape-left-step",
        ShapeKind.RightStep => "shape-right-step",
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null),
    };
}
