using Mochi.UI.Core;

namespace Mochi.UI.Layout;

/// <summary>
/// Measured and arranged widget node.
/// Bounds are expressed in the coordinate space of the layout pass.
/// Renderers are responsible for translating them into native coordinates.
/// </summary>
public sealed record LayoutNode(
    Widget Widget,
    Rect Bounds,
    IReadOnlyList<LayoutNode> Children);
