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
        var count = row.Children.Count;
        var children = new LayoutNode[count];
        var x = insets.Left;
        var maxHeight = 0d;
        var baseGap = 12d;
        var totalGap = Math.Max(0, count - 1) * baseGap;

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
            : Math.Max(0, constraints.MaxWidth - totalGap - insets.Left - insets.Right);
        var contentMaxHeight = double.IsInfinity(constraints.MaxHeight)
            ? double.PositiveInfinity
            : Math.Max(0, constraints.MaxHeight - insets.Top - insets.Bottom);
        var totalWeight = row.Children.Sum(child => child.Layout.FlexWeight);

        // First pass: measure natural (unconstrained) widths so wrapping text
        // keeps its intrinsic width when the row has enough room.
        var naturalWidths = new double[count];
        for (var index = 0; index < count; index++)
        {
            var childNode = LayoutWidget(
                row.Children[index],
                new Constraints(0, double.PositiveInfinity, 0, contentMaxHeight),
                Offset.Zero);
            naturalWidths[index] = childNode.Bounds.Width;
            maxHeight = Math.Max(maxHeight, childNode.Bounds.Height);
        }

        // If natural children exceed a finite parent width, shrink wrapping
        // text proportionally so no child escapes the parent content box
        // (ADR-0005/0006). Fixed-size widgets keep their natural width.
        var childMaxWidths = Enumerable.Repeat(double.PositiveInfinity, count).ToArray();
        if (double.IsFinite(availableWidth))
        {
            var naturalTotal = naturalWidths.Sum();
            var deficit = naturalTotal - availableWidth;
            if (deficit > 0)
            {
                var textIndices = Enumerable.Range(0, count)
                    .Where(i => row.Children[i] is Text { Overflow: TextOverflow.Visible }
                                && row.Children[i].Layout.FixedWidth is null)
                    .ToArray();
                var textNatural = textIndices.Sum(i => naturalWidths[i]);
                if (textNatural > 0)
                {
                    foreach (var i in textIndices)
                    {
                        var shrink = deficit * naturalWidths[i] / textNatural;
                        childMaxWidths[i] = Math.Max(24, naturalWidths[i] - shrink);
                    }
                }
            }
        }

        // Second pass: lay out fixed children with their capped widths first,
        // then distribute the leftover to flexible (Expanded/Flexible) children.
        var fixedWidth = 0d;
        for (var index = 0; index < count; index++)
        {
            var child = row.Children[index];
            if (child.Layout.FlexWeight > 0 && totalWeight > 0)
            {
                continue;
            }

            var childNode = LayoutWidget(
                child,
                new Constraints(0, childMaxWidths[index], 0, contentMaxHeight),
                new Offset(x, insets.Top));
            children[index] = childNode;
            fixedWidth += childNode.Bounds.Width;
        }

        var remainingWidth = double.IsInfinity(availableWidth)
            ? 0
            : Math.Max(0, availableWidth - fixedWidth);

        for (var index = 0; index < count; index++)
        {
            var child = row.Children[index];
            if (child.Layout.FlexWeight <= 0 || totalWeight <= 0)
            {
                continue;
            }

            var share = remainingWidth * child.Layout.FlexWeight / totalWeight;
            var childNode = LayoutWidget(
                child,
                new Constraints(share, share, 0, contentMaxHeight),
                new Offset(x, insets.Top));
            children[index] = childNode;
        }

        var contentWidth = count == 0
            ? insets.Right
            : children.Sum(c => c.Bounds.Width) + totalGap + insets.Right;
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
        var normalGap = Math.Max(0, normalCount - 1) * baseGap;
        var normalFree = Math.Max(0,
            size.Width - insets.Left - insets.Right - normalWidth - normalGap);
        var (leading, distributedGap) = Distribute(
            main,
            normalFree,
            normalCount,
            baseGap);
        x = insets.Left + leading;

        var endCount = endFlags.Count(f => f);
        var endWidth = children.Where((_, i) => endFlags[i]).Sum(c => c.Bounds.Width)
                       + Math.Max(0, endCount - 1) * distributedGap;
        var endX = size.Width - insets.Right - endWidth;

        for (var index = 0; index < count; index++)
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
