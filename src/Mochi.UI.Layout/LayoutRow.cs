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
        var contentMaxHeight = double.IsInfinity(constraints.MaxHeight)
            ? double.PositiveInfinity
            : Math.Max(0, constraints.MaxHeight - insets.Top - insets.Bottom);
        var fixedWidth = 0d;
        var totalWeight = row.Children.Sum(child => child.Layout.FlexWeight);

        foreach (var child in row.Children)
        {
            var childNode = LayoutWidget(
                child,
                new Constraints(0, double.PositiveInfinity, 0, contentMaxHeight),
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
                    contentMaxHeight)
                : new Constraints(0, double.PositiveInfinity, 0, contentMaxHeight);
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

        // Mirror of LayoutColumn: per-child alignment takes precedence over
        // the container's cross axis. HorizontalAlignment.End anchors to the
        // right of the parent content box; Center centers without advancing x.
        var endFlags = row.Children
            .Select(c => c.Layout.HorizontalAlignment == LayoutAlignment.End)
            .ToArray();
        var isAnchored = row.Children
            .Select(c => c.Layout.HorizontalAlignment is LayoutAlignment.End or LayoutAlignment.Center)
            .ToArray();
        var normalCount = isAnchored.Count(a => !a);
        var normalWidth = children.Where((_, i) => !isAnchored[i]).Sum(c => c.Bounds.Width);
        var normalGap = Math.Max(0, normalCount - 1) * 12;
        var normalFree = Math.Max(0,
            size.Width - insets.Left - insets.Right - normalWidth - normalGap);
        var (leading, distributedGap) = Distribute(
            main,
            normalFree,
            normalCount,
            12);
        x = insets.Left + leading;

        var endCount = endFlags.Count(f => f);
        var endWidth = children.Where((_, i) => endFlags[i]).Sum(c => c.Bounds.Width)
                       + Math.Max(0, endCount - 1) * distributedGap;
        var endX = size.Width - insets.Right - endWidth;

        for (var index = 0; index < children.Count; index++)
        {
            var child = children[index];
            var childLayout = row.Children[index].Layout;
            var effectiveCross = MapCross(childLayout.VerticalAlignment, cross);
            var childHeight = effectiveCross == CrossAxisAlignment.Stretch
                ? availableCross
                : child.Bounds.Height;
            var childY = CrossOffset(
                effectiveCross,
                availableCross,
                childHeight,
                insets.Top);

            double childX;
            if (endFlags[index])
            {
                childX = endX;
                endX += child.Bounds.Width + distributedGap;
            }
            else if (childLayout.HorizontalAlignment == LayoutAlignment.Center)
            {
                childX = insets.Left + Math.Max(
                    0,
                    (size.Width - insets.Left - insets.Right - child.Bounds.Width) / 2);
            }
            else
            {
                childX = x;
                x += child.Bounds.Width + distributedGap;
            }

            children[index] = child with
            {
                Bounds = child.Bounds with
                {
                    X = childX,
                    Y = childY,
                    Height = childHeight
                }
            };
        }

        return new LayoutNode(
            row,
            new Rect(origin.X, origin.Y, size.Width, size.Height),
            children);
    }

}
