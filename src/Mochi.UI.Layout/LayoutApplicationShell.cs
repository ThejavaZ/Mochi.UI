using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Runtime;

namespace Mochi.UI.Layout;

public static partial class LayoutEngine
{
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
        // Slot positions are expressed as parent-local Bounds on the child
        // LayoutNodes. Children inside each slot are measured locally, so
        // passing an origin into LayoutWidget would only be overwritten.
        var children = new List<LayoutNode>();
        var topHeight = scaffold.TopBar is null ? 0 : 56;
        var desktopRail = scaffold.BottomBar is AdaptiveNavigation adaptive &&
                          width >= adaptive.Breakpoint;
        var railWidth = desktopRail
            ? Math.Clamp(
                (scaffold.BottomBar as AdaptiveNavigation)!.EffectiveNavigationItems
                    .Max(item => item.Label.Length) * 8 + 48,
                88,
                220)
            : 0;
        var bottomHeight = scaffold.BottomBar is null || desktopRail ? 0 : 56;
        var bodyHeight = Math.Max(0, height - topHeight - bottomHeight);
        var bodyWidth = Math.Max(0, width - railWidth);

        if (scaffold.TopBar is not null)
        {
            var top = LayoutWidget(
                scaffold.TopBar,
                new Constraints(width, width, topHeight, topHeight),
                Offset.Zero);
            children.Add(top with
            {
                Bounds = new Rect(0, 0, width, topHeight)
            });
        }

        var body = LayoutWidget(
            scaffold.Body,
            new Constraints(bodyWidth, bodyWidth, bodyHeight, bodyHeight),
            Offset.Zero);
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
                Offset.Zero);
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
                Offset.Zero);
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
                Offset.Zero);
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

}
