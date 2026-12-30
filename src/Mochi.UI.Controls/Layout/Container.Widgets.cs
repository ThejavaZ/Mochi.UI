using Mochi.UI.Core;

namespace Mochi.UI.Controls;

/// <summary>A general-purpose styled surface with one optional child.</summary>
public sealed record Container(Widget? Child = null) : Widget
{
    public override IReadOnlyList<Widget> GetChildren() =>
        Child is null ? [] : [Child];
}

/// <summary>A fixed-column dashboard/grid layout.</summary>
public sealed record Grid(
    int Columns,
    IReadOnlyList<Widget> Children,
    double Spacing = 12) : Widget
{
    public Grid(int columns, double spacing = 12, params Widget[] children) :
        this(columns, (IReadOnlyList<Widget>)children, spacing)
    {
    }

    public override IReadOnlyList<Widget> GetChildren() => Children;
}

/// <summary>A standard row for settings, menus and list views.</summary>
public sealed record ListTile(
    Widget? Leading,
    Widget Title,
    Widget? Subtitle = null,
    Widget? Trailing = null,
    Action? OnClick = null) : Widget
{
    public override IReadOnlyList<Widget> GetChildren() =>
        new[] { Leading, Title, Subtitle, Trailing }.OfType<Widget>().ToArray();
}
