using Mochi.UI.Core;

namespace Mochi.UI.Controls;

/// <summary>
/// Arranges children vertically in a column layout.
/// </summary>
/// <param name="Children">The child widgets to arrange.</param>
public sealed record Column(IReadOnlyList<Widget> Children) : Widget
{
    /// <summary>Creates a Column from child widgets.</summary>
    public Column(params Widget[] children) : this((IReadOnlyList<Widget>)children) { }

    /// <summary>Creates a Column with a layout modifier.</summary>
    public Column(Modifier modifier, params Widget[] children) : this((IReadOnlyList<Widget>)children)
    {
        Layout = modifier;
    }

    /// <inheritdoc/>
    public override IReadOnlyList<Widget> GetChildren() => Children;
}

/// <summary>
/// Arranges children horizontally in a row layout.
/// </summary>
/// <param name="Children">The child widgets to arrange.</param>
public sealed record Row(IReadOnlyList<Widget> Children) : Widget
{
    /// <summary>Creates a Row from child widgets.</summary>
    public Row(params Widget[] children) : this((IReadOnlyList<Widget>)children) { }

    /// <summary>Creates a Row with a layout modifier.</summary>
    public Row(Modifier modifier, params Widget[] children) : this((IReadOnlyList<Widget>)children)
    {
        Layout = modifier;
    }

    /// <inheritdoc/>
    public override IReadOnlyList<Widget> GetChildren() => Children;
}

/// <summary>
/// Positions children overlaid on top of each other.
/// </summary>
/// <param name="Children">The child widgets to overlay.</param>
public sealed record Box(IReadOnlyList<Widget> Children) : Widget
{
    /// <summary>Creates a Box from child widgets.</summary>
    public Box(params Widget[] children) : this((IReadOnlyList<Widget>)children) { }

    /// <summary>Creates a Box with a layout modifier.</summary>
    public Box(Modifier modifier, params Widget[] children) : this((IReadOnlyList<Widget>)children)
    {
        Layout = modifier;
    }

    /// <inheritdoc/>
    public override IReadOnlyList<Widget> GetChildren() => Children;
}

/// <summary>
/// Positions children overlaid on top of each other, with later children on top.
/// Alias for <see cref="Box"/>.
/// </summary>
/// <param name="Children">The child widgets to stack.</param>
public sealed record Stack(IReadOnlyList<Widget> Children) : Widget
{
    /// <summary>Creates a Stack from child widgets.</summary>
    public Stack(params Widget[] children) : this((IReadOnlyList<Widget>)children) { }

    /// <summary>Creates a Stack with a layout modifier.</summary>
    public Stack(Modifier modifier, params Widget[] children) : this((IReadOnlyList<Widget>)children)
    {
        Layout = modifier;
    }

    /// <inheritdoc/>
    public override IReadOnlyList<Widget> GetChildren() => Children;
}

/// <summary>
/// An empty spacer widget for adding gaps between elements.
/// </summary>
/// <param name="Width">Horizontal space in pixels. Default is 0.</param>
/// <param name="Height">Vertical space in pixels. Default is 0.</param>
public sealed record Spacer(double Width = 0, double Height = 0) : Widget;
