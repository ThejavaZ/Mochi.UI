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
        var contentMaxWidth = double.IsInfinity(constraints.MaxWidth)
            ? double.PositiveInfinity
            : Math.Max(0, constraints.MaxWidth - insets.Left - insets.Right);
        var fixedHeight = 0d;
        var totalWeight = column.Children.Sum(child => child.Layout.FlexWeight);
        foreach (var child in column.Children)
        {
            var childNode = LayoutWidget(
                child,
                new Constraints(0, contentMaxWidth, 0, double.PositiveInfinity),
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
                    contentMaxWidth,
                    remainingHeight * child.Layout.FlexWeight / totalWeight,
                    remainingHeight * child.Layout.FlexWeight / totalWeight)
                : new Constraints(0, contentMaxWidth, 0, double.PositiveInfinity);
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
        // Per-child alignment takes precedence over the container's cross axis.
        // VerticalAlignment.End anchors a child to the bottom of the parent
        // content box; Center centers it in the available area; neither
        // advances the normal stacking cursor.
        var endFlags = column.Children
            .Select(c => c.Layout.VerticalAlignment == LayoutAlignment.End)
            .ToArray();
        var isAnchored = column.Children
            .Select(c => c.Layout.VerticalAlignment is LayoutAlignment.End or LayoutAlignment.Center)
            .ToArray();
        var normalCount = isAnchored.Count(a => !a);
        var normalHeight = children.Where((_, i) => !isAnchored[i]).Sum(c => c.Bounds.Height);
        var normalGap = Math.Max(0, normalCount - 1) * 12;
        var normalFree = Math.Max(0,
            size.Height - insets.Top - insets.Bottom - normalHeight - normalGap);
        var (leading, distributedGap) = Distribute(
            main,
            normalFree,
            normalCount,
            12);
        y = insets.Top + leading;

        var endCount = endFlags.Count(f => f);
        var endHeight = children.Where((_, i) => endFlags[i]).Sum(c => c.Bounds.Height)
                        + Math.Max(0, endCount - 1) * distributedGap;
        var endY = size.Height - insets.Bottom - endHeight;

        for (var index = 0; index < children.Count; index++)
        {
            var child = children[index];
            var childLayout = column.Children[index].Layout;
            var effectiveCross = MapCross(childLayout.HorizontalAlignment, cross);
            var childWidth = effectiveCross == CrossAxisAlignment.Stretch
                ? availableCross
                : child.Bounds.Width;
            var childX = CrossOffset(
                effectiveCross,
                availableCross,
                childWidth,
                insets.Left);

            double childY;
            if (endFlags[index])
            {
                childY = endY;
                endY += child.Bounds.Height + distributedGap;
            }
            else if (childLayout.VerticalAlignment == LayoutAlignment.Center)
            {
                childY = insets.Top + Math.Max(
                    0,
                    (size.Height - insets.Top - insets.Bottom - child.Bounds.Height) / 2);
            }
            else
            {
                childY = y;
                y += child.Bounds.Height + distributedGap;
            }

            children[index] = child with
            {
                Bounds = child.Bounds with
                {
                    X = childX,
                    Y = childY,
                    Width = childWidth
                }
            };
        }

        return new LayoutNode(
            column,
            new Rect(origin.X, origin.Y, size.Width, size.Height),
            children);
    }

}
