using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Runtime;

namespace Mochi.UI.Layout;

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
            AnimatedContent animated => LayoutAnimatedContent(animated, inner, origin, insets),
            AnimatedWidget animatedWidget => LayoutAnimatedWidget(animatedWidget, inner, origin, insets),
            ErrorBoundary errorBoundary => LayoutWidget(
                errorBoundary.HasError && errorBoundary.Fallback is not null
                    ? errorBoundary.Fallback
                    : errorBoundary.Child,
                inner,
                new Offset(origin.X + insets.Left, origin.Y + insets.Top)),
            Scaffold scaffold => LayoutScaffold(scaffold, inner, origin, insets),
            Row row => LayoutRow(row, inner, origin, insets),
            Box box => LayoutOverlay(box, inner, origin, insets),
            Stack stack => LayoutOverlay(stack, inner, origin, insets),
            ComponentView componentView => LayoutComponentView(
                componentView, inner, origin, insets),
            Card card => LayoutCard(card, inner, origin, insets),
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

    private static LayoutNode LayoutAnimatedContent(
        AnimatedContent animated,
        Constraints constraints,
        Offset origin,
        EdgeInsets insets)
    {
        var child = LayoutWidget(animated.Child, constraints, origin);
        return new LayoutNode(
            animated,
            child.Bounds,
            [child]);
    }

    private static LayoutNode LayoutAnimatedWidget(
        AnimatedWidget animatedWidget,
        Constraints constraints,
        Offset origin,
        EdgeInsets insets)
    {
        var child = LayoutWidget(animatedWidget.Child, constraints, origin);
        return new LayoutNode(
            animatedWidget,
            child.Bounds,
            [child]);
    }

    private static LayoutNode LayoutScaffold(
        Scaffold scaffold,
        Constraints constraints,
        Offset origin,
        EdgeInsets insets) =>
        LayoutApplicationShell(scaffold, constraints, origin, insets);

    private static LayoutNode LayoutApplicationShell(
        Scaffold scaffold,
        Constraints constraints,
        Offset origin,
        EdgeInsets insets)
    {
        var width = double.IsInfinity(constraints.MaxWidth)
            ? 800
            : constraints.MaxWidth;
        var height = double.IsInfinity(constraints.MaxHeight)
            ? 600
            : constraints.MaxHeight;
        var children = new List<LayoutNode>();
        var topHeight = scaffold.TopBar is null ? 0 : 56;
        var desktopRail = scaffold.BottomBar is AdaptiveNavigation adaptive &&
                          width >= adaptive.Breakpoint;
        var railWidth = desktopRail ? 88 : 0;
        var bottomHeight = scaffold.BottomBar is null || desktopRail ? 0 : 56;
        var bodyHeight = Math.Max(0, height - topHeight - bottomHeight);
        var bodyWidth = Math.Max(0, width - railWidth);

        if (scaffold.TopBar is not null)
        {
            var top = LayoutWidget(
                scaffold.TopBar,
                new Constraints(width, width, topHeight, topHeight),
                new Offset(0, 0));
            children.Add(top with
            {
                Bounds = new Rect(0, 0, width, topHeight)
            });
        }

        var body = LayoutWidget(
            scaffold.Body,
            new Constraints(bodyWidth, bodyWidth, bodyHeight, bodyHeight),
            new Offset(railWidth, topHeight));
        children.Add(body with
        {
            Bounds = new Rect(railWidth, topHeight, bodyWidth, bodyHeight)
        });

        if (scaffold.Fab is not null)
        {
            var fabSize = 56d;
            var fab = LayoutWidget(
                scaffold.Fab,
                new Constraints(fabSize, fabSize, fabSize, fabSize),
                new Offset(bodyWidth - fabSize - 24, height - bottomHeight - fabSize - 24));
            children.Add(fab with
            {
                Bounds = new Rect(
                    Math.Max(railWidth, width - fabSize - 24),
                    Math.Max(0, height - bottomHeight - fabSize - 24),
                    fabSize,
                    fabSize)
            });
        }

        if (scaffold.BottomBar is not null)
        {
            var navigationWidth = desktopRail ? railWidth : width;
            var navigationHeight = desktopRail ? bodyHeight : bottomHeight;
            var navigationY = desktopRail ? topHeight : height - bottomHeight;
            var bottom = LayoutWidget(
                scaffold.BottomBar,
                new Constraints(
                    navigationWidth,
                    navigationWidth,
                    navigationHeight,
                    navigationHeight),
                new Offset(0, navigationY));
            children.Add(bottom with
            {
                Bounds = new Rect(0, navigationY, navigationWidth, navigationHeight)
            });
        }

        if (scaffold.SideDrawer is not null)
        {
            var drawer = LayoutWidget(
                scaffold.SideDrawer,
                new Constraints(280, 280, bodyHeight, bodyHeight),
                new Offset(0, topHeight));
            children.Add(drawer with
            {
                Bounds = new Rect(0, topHeight, 280, bodyHeight)
            });
        }

        if (scaffold.ModalDialog is not null)
        {
            var dialogWidth = Math.Min(420, width - 32);
            var dialogHeight = Math.Min(280, height - topHeight - bottomHeight - 32);
            var dialog = LayoutWidget(
                scaffold.ModalDialog,
                new Constraints(dialogWidth, dialogWidth, dialogHeight, dialogHeight),
                Offset.Zero);
            children.Add(dialog with
            {
                Bounds = new Rect(
                    (width - dialogWidth) / 2,
                    topHeight + (bodyHeight - dialogHeight) / 2,
                    dialogWidth,
                    dialogHeight)
            });
        }

        if (scaffold.SnackBar is not null)
        {
            var snackbarWidth = Math.Min(360, width - 32);
            var snackbarHeight = 56d;
            var snackbar = LayoutWidget(
                scaffold.SnackBar,
                new Constraints(snackbarWidth, snackbarWidth, snackbarHeight, snackbarHeight),
                Offset.Zero);
            children.Add(snackbar with
            {
                Bounds = new Rect(
                    (width - snackbarWidth) / 2,
                    height - bottomHeight - snackbarHeight - 16,
                    snackbarWidth,
                    snackbarHeight)
            });
        }

        if (scaffold.Sheet is not null)
        {
            var sheetHeight = Math.Min(280, height - topHeight - bottomHeight - 16);
            var sheet = LayoutWidget(
                scaffold.Sheet,
                new Constraints(width, width, sheetHeight, sheetHeight),
                Offset.Zero);
            children.Add(sheet with
            {
                Bounds = new Rect(0, height - sheetHeight, width, sheetHeight)
            });
        }

        return new LayoutNode(
            scaffold,
            new Rect(origin.X, origin.Y, width, height),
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
            Icon icon => new Size(icon.Size, icon.Size),
            IconButton iconButton => new Size(iconButton.Size, iconButton.Size),
            Select => new Size(240, 40),
            DatePicker => new Size(240, 40),
            TimePicker => new Size(240, 40),
            Slider => new Size(240, 32),
            ProgressBar => new Size(240, 8),
            ProgressRing ring => new Size(ring.Size, ring.Size),
            StatCard => new Size(180, 100),
            AdaptiveNavigation => new Size(240, 56),
            Switch => new Size(44, 24),
            Checkbox => new Size(160, 24),
            RadioButton => new Size(160, 24),
            Alert => new Size(200, 40),
            Divider divider => new Size(
                double.IsFinite(constraints.MaxWidth) ? constraints.MaxWidth : 200,
                divider.Thickness),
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
        constraints.Constrain(new Size(
            ResolveDimension(
                size.Width,
                widget.Layout.FixedWidth,
                widget.Layout.MinimumWidth,
                widget.Layout.MaximumWidth,
                widget.Layout.FillMaxWidth ? constraints.MaxWidth : null),
            ResolveDimension(
                size.Height,
                widget.Layout.FixedHeight,
                widget.Layout.MinimumHeight,
                widget.Layout.MaximumHeight,
                widget.Layout.FillMaxHeight ? constraints.MaxHeight : null)));

    private static double ResolveDimension(
        double value,
        double? fixedValue,
        double? minimum,
        double? maximum,
        double? fillValue)
    {
        var resolved = fixedValue ?? fillValue ?? value;
        if (minimum is not null)
        {
            resolved = Math.Max(resolved, minimum.Value);
        }

        if (maximum is not null)
        {
            resolved = Math.Min(resolved, maximum.Value);
        }

        return resolved;
    }

    private static (double Leading, double Gap) Distribute(
        MainAxisAlignment alignment,
        double freeSpace,
        int count,
        double baseGap)
    {
        if (count == 0)
        {
            return (0, baseGap);
        }

        return alignment switch
        {
            MainAxisAlignment.Center => (freeSpace / 2, baseGap),
            MainAxisAlignment.End => (freeSpace, baseGap),
            MainAxisAlignment.SpaceBetween when count > 1 =>
                (0, baseGap + freeSpace / (count - 1)),
            MainAxisAlignment.SpaceAround =>
                (freeSpace / count / 2, baseGap + freeSpace / count),
            MainAxisAlignment.SpaceEvenly =>
                (freeSpace / (count + 1), baseGap + freeSpace / (count + 1)),
            _ => (0, baseGap)
        };
    }

    private static double CrossOffset(
        CrossAxisAlignment alignment,
        double available,
        double child,
        double start) =>
        start + (alignment switch
        {
            CrossAxisAlignment.Center => (available - child) / 2,
            CrossAxisAlignment.End => available - child,
            _ => 0
        });
}
