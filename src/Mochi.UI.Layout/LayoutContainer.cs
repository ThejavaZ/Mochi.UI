using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Runtime;

namespace Mochi.UI.Layout;

public static partial class LayoutEngine
{
    private static LayoutNode LayoutOverlay(
        Widget widget,
        Constraints constraints,
        Offset origin,
        EdgeInsets insets)
    {
        var size = constraints.Constrain(new Size(
            constraints.MinWidth,
            constraints.MinHeight));
        size = ApplyFill(widget, constraints, size);
        var children = widget.GetChildren()
            .Select(child => LayoutWidget(
                child,
                new Constraints(0, size.Width, 0, size.Height),
                new Offset(insets.Left, insets.Top)))
            .ToArray();

        return new LayoutNode(
            widget,
            new Rect(origin.X, origin.Y, size.Width, size.Height),
            children);
    }

    private static LayoutNode LayoutComponentView(
        ComponentView view,
        Constraints inner,
        Offset origin,
        EdgeInsets insets)
    {
        // Transparent container: lay the child inside and mirror its bounds so
        // the element tree and the layout tree stay aligned index-for-index.
        var child = LayoutWidget(
            view.GetChildren()[0],
            inner,
            new Offset(insets.Left, insets.Top));

        var size = inner.Constrain(new Size(
            child.Bounds.Width + insets.Left + insets.Right,
            child.Bounds.Height + insets.Top + insets.Bottom));
        size = ApplyFill(view, inner, size);

        return new LayoutNode(
            view,
            new Rect(origin.X, origin.Y, size.Width, size.Height),
            [child]);
    }

    private const double CardContentPadding = 20;

    private static LayoutNode LayoutCard(
        Card card,
        Constraints constraints,
        Offset origin,
        EdgeInsets insets)
    {
        // Card's intrinsic 20px content padding lives here, once. The native
        // Border has no Padding so children are positioned by LayoutEngine
        // inside the card's Canvas with parent-local coordinates.
        var padding = new EdgeInsets(
            insets.Left + CardContentPadding,
            insets.Top + CardContentPadding,
            insets.Right + CardContentPadding,
            insets.Bottom + CardContentPadding);
        var inner = RemoveInsets(constraints, padding);

        // Two-pass measurement, like LayoutColumn/LayoutRow:
        // 1) measure children with the available width to discover the
        //    card's natural size;
        // 2) re-lay them with the FINAL card width so Center()/Stretch never
        //    measure against the parent viewport and escape the card.
        var measured = new List<LayoutNode>();
        var y = padding.Top;
        var maxWidth = 0d;

        foreach (var child in card.Children)
        {
            var node = LayoutWidget(
                child,
                new Constraints(0, inner.MaxWidth, 0, double.PositiveInfinity),
                Offset.Zero);
            measured.Add(node);
            y += node.Bounds.Height + 12;
            maxWidth = Math.Max(maxWidth, node.Bounds.Width);
        }

        var contentHeight = measured.Count == 0 ? padding.Top : y - 12;
        var size = constraints.Constrain(new Size(
            maxWidth + padding.Left + padding.Right,
            contentHeight + padding.Bottom));
        size = ApplyFill(card, constraints, size);

        var contentWidth = Math.Max(0, size.Width - padding.Left - padding.Right);
        var children = new List<LayoutNode>(measured.Count);
        y = padding.Top;
        foreach (var child in card.Children)
        {
            children.Add(LayoutWidget(
                child,
                new Constraints(0, contentWidth, 0, double.PositiveInfinity),
                new Offset(padding.Left, y)));
            y += children[^1].Bounds.Height + 12;
        }

        return new LayoutNode(
            card,
            new Rect(origin.X, origin.Y, size.Width, size.Height),
            children);
    }

}
