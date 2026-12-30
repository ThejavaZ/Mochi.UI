using Mochi.UI.Core;

namespace Mochi.UI.Controls;

/// <summary>
/// Convenience helpers that anchor a widget to its parent's content box using
/// existing <see cref="Modifier"/> alignment and fill properties — no new
/// layout node types (see ADR-0005, ADR-0009).
/// Import with <c>using static Mochi.UI.Controls.Anchor;</c>.
/// </summary>
public static class Anchor
{
    public static Widget Align(
        Widget child,
        LayoutAlignment horizontal,
        LayoutAlignment vertical) =>
        child with
        {
            Layout = child.Layout with
            {
                HorizontalAlignment = horizontal,
                VerticalAlignment = vertical
            }
        };

    /// <summary>Anchors to the bottom of the parent's content box.</summary>
    public static Widget Bottom(Widget child) =>
        Align(child, LayoutAlignment.Start, LayoutAlignment.End);

    /// <summary>Anchors to the top-left of the parent's content box.</summary>
    public static Widget Top(Widget child) =>
        Align(child, LayoutAlignment.Start, LayoutAlignment.Start);

    /// <summary>Anchors to the right of the parent's content box.</summary>
    public static Widget Right(Widget child) =>
        Align(child, LayoutAlignment.End, LayoutAlignment.Start);

    /// <summary>Anchors to the left of the parent's content box.</summary>
    public static Widget Left(Widget child) =>
        Align(child, LayoutAlignment.Start, LayoutAlignment.Start);

    /// <summary>Centers inside the parent's content box (both axes).</summary>
    public static Widget Center(Widget child) =>
        Align(child, LayoutAlignment.Center, LayoutAlignment.Center);

    /// <summary>Fills the parent's content box (remaining free space in Column/Row).</summary>
    public static Widget Fill(Widget child) =>
        Align(
            child with { Layout = child.Layout.FillMaxSize().Expanded() },
            LayoutAlignment.Stretch,
            LayoutAlignment.Stretch);
}
