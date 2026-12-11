using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Runtime;

namespace Mochi.UI.Layout;

public static partial class LayoutEngine
{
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

        // Modifier.Center()/alignments steer the axes of a column:
        // HorizontalAlignment maps to the cross axis, VerticalAlignment to
        // the main axis (the layout engine only read CrossAxisAlignment
        // before, so Center() used to do nothing).
        var cross = column.Layout.HorizontalAlignment switch
        {
            LayoutAlignment.Center => CrossAxisAlignment.Center,
            LayoutAlignment.End => CrossAxisAlignment.End,
            LayoutAlignment.Stretch => CrossAxisAlignment.Stretch,
            _ => column.Layout.CrossAxis
        };
        var main = column.Layout.VerticalAlignment switch
        {
            LayoutAlignment.Center => MainAxisAlignment.Center,
            LayoutAlignment.End => MainAxisAlignment.End,
            _ => column.Layout.MainAxis
        };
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
        var availableCross = Math.Max(0, size.Width - insets.Left - insets.Right);
        var totalChildren = children.Sum(child => child.Bounds.Height);
        var freeSpace = Math.Max(0, size.Height - insets.Top - insets.Bottom - totalChildren - gap);
        var (leading, distributedGap) = Distribute(
            main,
            freeSpace,
            children.Count,
            12);
        y = insets.Top + leading;

        for (var index = 0; index < children.Count; index++)
        {
            var child = children[index];
            var childWidth = cross == CrossAxisAlignment.Stretch
                ? availableCross
                : child.Bounds.Width;
            var childX = CrossOffset(
                cross,
                availableCross,
                childWidth,
                insets.Left);
            children[index] = child with
            {
                Bounds = child.Bounds with
                {
                    X = childX,
                    Y = y,
                    Width = childWidth
                }
            };
            y += child.Bounds.Height + distributedGap;
        }

        return new LayoutNode(
            column,
            new Rect(origin.X, origin.Y, size.Width, size.Height),
            children);
    }

}
