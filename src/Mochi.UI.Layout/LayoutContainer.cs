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

    private static LayoutNode LayoutCard(
        Card card,
        Constraints inner,
        Offset origin,
        EdgeInsets insets)
    {
        // The native Card is a vertical StackPanel: lay children stacked so
        // each gets a real size (LayoutLeaf would give the card 0×0 and the
        // renderer would collapse it to invisible).
        var children = new List<LayoutNode>();
        var y = insets.Top;
        var maxWidth = 0d;

        foreach (var child in card.Children)
        {
            var node = LayoutWidget(
                child,
                new Constraints(0, inner.MaxWidth, 0, double.PositiveInfinity),
                new Offset(insets.Left, y));
            children.Add(node);
            y += node.Bounds.Height + 12;
            maxWidth = Math.Max(maxWidth, node.Bounds.Width);
        }

        var contentHeight = children.Count == 0 ? insets.Top : y - 12;
        var size = inner.Constrain(new Size(
            maxWidth + insets.Left + insets.Right,
            contentHeight + insets.Bottom));
        size = ApplyFill(card, inner, size);

        return new LayoutNode(
            card,
            new Rect(origin.X, origin.Y, size.Width, size.Height),
            children);
    }

}
