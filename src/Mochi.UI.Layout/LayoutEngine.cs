using Mochi.UI.Controls;
using Mochi.UI.Core;

namespace Mochi.UI.Layout;

public sealed record LayoutNode(
    Widget Widget,
    Rect Bounds,
    IReadOnlyList<LayoutNode> Children);

public static class LayoutEngine
{
    public static LayoutNode Layout(Widget widget, Constraints constraints) =>
        LayoutWidget(widget, constraints, Offset.Zero);

    private static LayoutNode LayoutWidget(
        Widget widget,
        Constraints constraints,
        Offset origin)
    {
        var insets = widget.Layout.Insets;
        var inner = RemoveInsets(constraints, insets);

        return widget switch
        {
            Column column => LayoutColumn(column, inner, origin, insets),
            Row row => LayoutRow(row, inner, origin, insets),
            Box box => LayoutOverlay(box, inner, origin, insets),
            Stack stack => LayoutOverlay(stack, inner, origin, insets),
            _ => LayoutLeaf(widget, inner, origin, insets)
        };
    }

    private static LayoutNode LayoutColumn(
        Column column,
        Constraints constraints,
        Offset origin,
        EdgeInsets insets)
    {
        var children = new List<LayoutNode>();
        var y = insets.Top;
        var maxWidth = 0d;
        var gap = Math.Max(0, column.Children.Count - 1) * 12;
        var availableHeight = double.IsInfinity(constraints.MaxHeight)
            ? double.PositiveInfinity
            : Math.Max(0, constraints.MaxHeight - gap - insets.Top - insets.Bottom);
        var fixedHeight = 0d;
        var totalWeight = column.Children.Sum(child => child.Layout.FlexWeight);
        foreach (var child in column.Children)
        {
            var childNode = LayoutWidget(
                child,
                new Constraints(0, constraints.MaxWidth, 0, double.PositiveInfinity),
                Offset.Zero);
            if (child.Layout.FlexWeight <= 0)
            {
                fixedHeight += childNode.Bounds.Height;
            }

            maxWidth = Math.Max(maxWidth, childNode.Bounds.Width);
        }

        var remainingHeight = double.IsInfinity(availableHeight)
            ? 0
            : Math.Max(0, availableHeight - fixedHeight);

        for (var index = 0; index < column.Children.Count; index++)
        {
            var child = column.Children[index];
            var childConstraints = child.Layout.FlexWeight > 0 && totalWeight > 0
                ? new Constraints(
                    0,
                    constraints.MaxWidth,
                    remainingHeight * child.Layout.FlexWeight / totalWeight,
                    remainingHeight * child.Layout.FlexWeight / totalWeight)
                : new Constraints(0, constraints.MaxWidth, 0, double.PositiveInfinity);
            var childNode = LayoutWidget(child, childConstraints, new Offset(insets.Left, y));
            children.Add(childNode);
            y += childNode.Bounds.Height + 12;
        }

        var contentHeight = children.Count == 0 ? 0 : y - 12 + insets.Bottom;
        var size = constraints.Constrain(new Size(
            maxWidth + insets.Left + insets.Right,
            contentHeight));
        size = ApplyFill(column, constraints, size);

        return new LayoutNode(
            column,
            new Rect(origin.X, origin.Y, size.Width, size.Height),
            children);
    }

    private static LayoutNode LayoutRow(
        Row row,
        Constraints constraints,
        Offset origin,
        EdgeInsets insets)
    {
        var children = new List<LayoutNode>();
        var x = insets.Left;
        var maxHeight = 0d;
        var gap = Math.Max(0, row.Children.Count - 1) * 12;
        var availableWidth = double.IsInfinity(constraints.MaxWidth)
            ? double.PositiveInfinity
            : Math.Max(0, constraints.MaxWidth - gap - insets.Left - insets.Right);
        var fixedWidth = 0d;
        var totalWeight = row.Children.Sum(child => child.Layout.FlexWeight);

        foreach (var child in row.Children)
        {
            var childNode = LayoutWidget(
                child,
                new Constraints(0, double.PositiveInfinity, 0, constraints.MaxHeight),
                Offset.Zero);
            if (child.Layout.FlexWeight <= 0)
            {
                fixedWidth += childNode.Bounds.Width;
            }

            maxHeight = Math.Max(maxHeight, childNode.Bounds.Height);
        }

        var remainingWidth = double.IsInfinity(availableWidth)
            ? 0
            : Math.Max(0, availableWidth - fixedWidth);

        for (var index = 0; index < row.Children.Count; index++)
        {
            var child = row.Children[index];
            var childConstraints = child.Layout.FlexWeight > 0 && totalWeight > 0
                ? new Constraints(
                    remainingWidth * child.Layout.FlexWeight / totalWeight,
                    remainingWidth * child.Layout.FlexWeight / totalWeight,
                    0,
                    constraints.MaxHeight)
                : new Constraints(0, double.PositiveInfinity, 0, constraints.MaxHeight);
            var childNode = LayoutWidget(child, childConstraints, new Offset(x, insets.Top));
            children.Add(childNode);
            x += childNode.Bounds.Width + 12;
        }

        var contentWidth = children.Count == 0 ? 0 : x - 12 + insets.Right;
        var size = constraints.Constrain(new Size(
            contentWidth,
            maxHeight + insets.Top + insets.Bottom));
        size = ApplyFill(row, constraints, size);

        return new LayoutNode(
            row,
            new Rect(origin.X, origin.Y, size.Width, size.Height),
            children);
    }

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

    private static LayoutNode LayoutLeaf(
        Widget widget,
        Constraints constraints,
        Offset origin,
        EdgeInsets insets)
    {
        var intrinsic = widget switch
        {
            Text text => new Size(text.Value.Length * text.FontSize * 0.55, text.FontSize * 1.25),
            Button button => new Size(Math.Max(80, button.Label.Length * 8 + 32), 40),
            TextField => new Size(240, 40),
            PasswordField => new Size(240, 40),
            Select => new Size(240, 40),
            DatePicker => new Size(240, 40),
            TimePicker => new Size(240, 40),
            Slider => new Size(240, 32),
            ProgressBar => new Size(240, 8),
            ProgressRing ring => new Size(ring.Size, ring.Size),
            Spacer spacer => new Size(spacer.Width, spacer.Height),
            _ => Size.Zero
        };
        var size = constraints.Constrain(new Size(
            intrinsic.Width + insets.Left + insets.Right,
            intrinsic.Height + insets.Top + insets.Bottom));
        size = ApplyFill(widget, constraints, size);

        return new LayoutNode(
            widget,
            new Rect(origin.X, origin.Y, size.Width, size.Height),
            []);
    }

    private static Constraints RemoveInsets(Constraints constraints, EdgeInsets insets) =>
        new(
            Math.Max(0, constraints.MinWidth - insets.Left - insets.Right),
            Math.Max(0, constraints.MaxWidth - insets.Left - insets.Right),
            Math.Max(0, constraints.MinHeight - insets.Top - insets.Bottom),
            Math.Max(0, constraints.MaxHeight - insets.Top - insets.Bottom));

    private static Size ApplyFill(Widget widget, Constraints constraints, Size size) =>
        new(
            widget.Layout.FillMaxWidth && !double.IsInfinity(constraints.MaxWidth)
                ? constraints.MaxWidth
                : size.Width,
            widget.Layout.FillMaxHeight && !double.IsInfinity(constraints.MaxHeight)
                ? constraints.MaxHeight
                : size.Height);
}
