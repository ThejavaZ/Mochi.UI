using Mochi.UI.Core;

namespace Mochi.UI.Controls;

public sealed record Text(string Value, double FontSize = 24) : Widget;

public sealed record Column(IReadOnlyList<Widget> Children) : Widget
{
    public Column(params Widget[] children) : this((IReadOnlyList<Widget>)children) { }
}

public sealed record Button(string Label, Action OnClick) : Widget;

/// <summary>Declarative factories for creating Mochi widgets without constructor noise.</summary>
public static class Widgets
{
    public static Column Column(params Widget[] children) => new(children);

    public static Text Text(string value, double fontSize = 24) => new(value, fontSize);

    public static Button Button(string label, Action onClick) => new(label, onClick);
}
