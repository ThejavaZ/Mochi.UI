using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Runtime;

namespace Mochi.UI.Layout;

public static partial class LayoutEngine
{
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

        // Same axis mapping as LayoutColumn, swapped: for a row,
        // HorizontalAlignment steers the main axis and VerticalAlignment
        // the cross axis.
        var main = row.Layout.HorizontalAlignment switch
        {
            LayoutAlignment.Center => MainAxisAlignment.Center,
            LayoutAlignment.End => MainAxisAlignment.End,
            _ => row.Layout.MainAxis
        };
        var cross = row.Layout.VerticalAlignment switch
        {
            LayoutAlignment.Center => CrossAxisAlignment.Center,
            LayoutAlignment.End => CrossAxisAlignment.End,
            LayoutAlignment.Stretch => CrossAxisAlignment.Stretch,
            _ => row.Layout.CrossAxis
        };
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
        var availableCross = Math.Max(0, size.Height - insets.Top - insets.Bottom);
        var totalChildren = children.Sum(child => child.Bounds.Width);
        var freeSpace = Math.Max(0, size.Width - insets.Left - insets.Right - totalChildren - gap);
        var (leading, distributedGap) = Distribute(
            main,
            freeSpace,
            children.Count,
            12);
        x = insets.Left + leading;

        for (var index = 0; index < children.Count; index++)
        {
            var child = children[index];
            var childHeight = cross == CrossAxisAlignment.Stretch
                ? availableCross
                : child.Bounds.Height;
            var childY = CrossOffset(
                cross,
                availableCross,
                childHeight,
                insets.Top);
            children[index] = child with
            {
                Bounds = child.Bounds with
                {
                    X = x,
                    Y = childY,
                    Height = childHeight
                }
            };
            x += child.Bounds.Width + distributedGap;
        }

        return new LayoutNode(
            row,
            new Rect(origin.X, origin.Y, size.Width, size.Height),
            children);
    }

}
