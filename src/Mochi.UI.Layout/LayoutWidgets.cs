using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Runtime;

namespace Mochi.UI.Layout;

public static partial class LayoutEngine
{
    private static LayoutNode LayoutContainer(
        Container container,
        Constraints constraints,
        Offset origin,
        EdgeInsets insets)
    {
        var inner = RemoveInsets(constraints, insets);
        var children = container.Child is null
            ? []
            : new[] { LayoutWidget(container.Child, inner, new Offset(insets.Left, insets.Top)) };
        var childSize = children.Length == 0 ? Size.Zero : children[0].Bounds.Size;
        var size = constraints.Constrain(new Size(
            childSize.Width + insets.Left + insets.Right,
            childSize.Height + insets.Top + insets.Bottom));
        size = ApplyFill(container, constraints, size);
        return new LayoutNode(
            container,
            new Rect(origin.X, origin.Y, size.Width, size.Height),
            children);
    }

    private static LayoutNode LayoutGrid(
        Grid grid,
        Constraints constraints,
        Offset origin,
        EdgeInsets insets)
    {
        var columns = Math.Max(1, grid.Columns);
        var spacing = Math.Max(0, grid.Spacing);
        var availableWidth = double.IsFinite(constraints.MaxWidth)
            ? Math.Max(0, constraints.MaxWidth - insets.Left - insets.Right)
            : double.PositiveInfinity;
        var cellWidth = double.IsFinite(availableWidth)
            ? Math.Max(0, (availableWidth - (columns - 1) * spacing) / columns)
            : double.PositiveInfinity;
        var childLayouts = new LayoutNode[grid.Children.Count];
        var rowHeights = new double[(grid.Children.Count + columns - 1) / columns];
        var naturalCellWidth = 0d;

        for (var index = 0; index < grid.Children.Count; index++)
        {
            var measured = LayoutWidget(
                grid.Children[index],
                new Constraints(0, cellWidth, 0, double.PositiveInfinity),
                Offset.Zero);
            naturalCellWidth = Math.Max(naturalCellWidth, measured.Bounds.Width);
            rowHeights[index / columns] = Math.Max(
                rowHeights[index / columns],
                measured.Bounds.Height);
        }

        if (!double.IsFinite(cellWidth))
        {
            // Never pass infinite cell width to children: visible text would
            // take infinite bounds and escape the grid (ADR-0005/0006).
            cellWidth = Math.Max(180, naturalCellWidth);
        }

        var contentHeight = rowHeights.Sum() + Math.Max(0, rowHeights.Length - 1) * spacing;
        var size = constraints.Constrain(new Size(
            double.IsFinite(availableWidth)
                ? availableWidth + insets.Left + insets.Right
                : columns * cellWidth + (columns - 1) * spacing + insets.Left + insets.Right,
            contentHeight + insets.Top + insets.Bottom));
        size = ApplyFill(grid, constraints, size);

        for (var index = 0; index < grid.Children.Count; index++)
        {
            var row = index / columns;
            var column = index % columns;
            var x = insets.Left + column * (cellWidth + spacing);
            var y = insets.Top + rowHeights.Take(row).Sum() + row * spacing;
            childLayouts[index] = LayoutWidget(
                grid.Children[index],
                new Constraints(cellWidth, cellWidth, rowHeights[row], rowHeights[row]),
                new Offset(x, y));
        }

        return new LayoutNode(
            grid,
            new Rect(origin.X, origin.Y, size.Width, size.Height),
            childLayouts);
    }

    private static LayoutNode LayoutScrollable(
        Widget widget,
        Constraints constraints,
        Offset origin,
        EdgeInsets insets)
    {
        var contentMaxWidth = double.IsFinite(constraints.MaxWidth)
            ? Math.Max(0, constraints.MaxWidth - insets.Left - insets.Right)
            : double.PositiveInfinity;
        var children = widget.GetChildren();
        var nodes = new LayoutNode[children.Count];
        var y = insets.Top;
        var maxWidth = 0d;

        for (var index = 0; index < children.Count; index++)
        {
            var node = LayoutWidget(
                children[index],
                new Constraints(0, contentMaxWidth, 0, double.PositiveInfinity),
                new Offset(insets.Left, y));
            nodes[index] = node;
            y += node.Bounds.Height + 12;
            maxWidth = Math.Max(maxWidth, node.Bounds.Width);
        }

        var contentHeight = Math.Max(
            constraints.MinHeight,
            (children.Count == 0 ? 0 : y - 12) + insets.Bottom);
        var size = constraints.Constrain(new Size(
            double.IsFinite(contentMaxWidth)
                ? contentMaxWidth + insets.Left + insets.Right
                : maxWidth + insets.Left + insets.Right,
            contentHeight));
        size = ApplyFill(widget, constraints, size);
        return new LayoutNode(
            widget,
            new Rect(origin.X, origin.Y, size.Width, size.Height),
            nodes);
    }

    private static LayoutNode LayoutListTile(
        ListTile tile,
        Constraints constraints,
        Offset origin,
        EdgeInsets insets)
    {
        var contentWidth = double.IsFinite(constraints.MaxWidth)
            ? Math.Max(0, constraints.MaxWidth - insets.Left - insets.Right)
            : double.PositiveInfinity;
        var children = tile.GetChildren();
        var layouts = new List<LayoutNode>(children.Count);
        var gap = 12d;
        var leading = tile.Leading is null
            ? null
            : LayoutWidget(
                tile.Leading,
                new Constraints(0, contentWidth, 0, double.PositiveInfinity),
                new Offset(insets.Left, insets.Top));
        var leadingWidth = leading?.Bounds.Width ?? 0;
        var textX = insets.Left + (leading is null ? 0 : leadingWidth + gap);
        var trailing = tile.Trailing is null
            ? null
            : LayoutWidget(
                tile.Trailing,
                new Constraints(0, contentWidth, 0, double.PositiveInfinity),
                Offset.Zero);
        var trailingWidth = trailing?.Bounds.Width ?? 0;
        var textWidth = Math.Max(0, contentWidth - (textX - insets.Left) -
            (trailing is null ? 0 : trailingWidth + gap));
        var title = LayoutWidget(
            tile.Title,
            new Constraints(0, textWidth, 0, double.PositiveInfinity),
            new Offset(textX, insets.Top));
        var subtitle = tile.Subtitle is null
            ? null
            : LayoutWidget(
                tile.Subtitle,
                new Constraints(0, textWidth, 0, double.PositiveInfinity),
                new Offset(textX, insets.Top + title.Bounds.Height + 4));
        var maxHeight = Math.Max(
            Math.Max(leading?.Bounds.Height ?? 0, trailing?.Bounds.Height ?? 0),
            title.Bounds.Height + (subtitle?.Bounds.Height + 4 ?? 0));

        foreach (var child in children)
        {
            if (ReferenceEquals(child, tile.Leading) && leading is not null)
            {
                layouts.Add(leading);
            }
            else if (ReferenceEquals(child, tile.Title))
            {
                layouts.Add(title);
            }
            else if (ReferenceEquals(child, tile.Subtitle) && subtitle is not null)
            {
                layouts.Add(subtitle);
            }
            else if (ReferenceEquals(child, tile.Trailing) && trailing is not null)
            {
                layouts.Add(trailing with
                {
                    Bounds = trailing.Bounds with
                    {
                        X = double.IsFinite(contentWidth)
                            ? constraints.MaxWidth - insets.Right - trailing.Bounds.Width
                            : textX + textWidth + gap,
                        Y = insets.Top
                    }
                });
            }
        }

        var size = constraints.Constrain(new Size(
            double.IsFinite(contentWidth)
                ? contentWidth + insets.Left + insets.Right
                : textX + textWidth + trailingWidth + insets.Right,
            Math.Max(48, maxHeight) + insets.Top + insets.Bottom));
        size = ApplyFill(tile, constraints, size);
        return new LayoutNode(
            tile,
            new Rect(origin.X, origin.Y, size.Width, size.Height),
            layouts);
    }
}
