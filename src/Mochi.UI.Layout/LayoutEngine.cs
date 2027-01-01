using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Runtime;

namespace Mochi.UI.Layout;

public static partial class LayoutEngine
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

        // Containers receive the full parent constraints and apply their own
        // insets once (RemoveInsets for content, insets for position/size).
        // Only ErrorBoundary delegates with reduced constraints + offset.
        return widget switch
        {
            Column column => LayoutColumn(column, constraints, origin, insets),
            AnimatedContent animated => LayoutAnimatedContent(animated, constraints, origin, insets),
            AnimatedWidget animatedWidget => LayoutAnimatedWidget(animatedWidget, constraints, origin, insets),
            ErrorBoundary errorBoundary => LayoutWidget(
                errorBoundary.HasError && errorBoundary.Fallback is not null
                    ? errorBoundary.Fallback
                    : errorBoundary.Child,
                inner,
                new Offset(origin.X + insets.Left, origin.Y + insets.Top)),
            Scaffold scaffold => LayoutScaffold(scaffold, constraints, origin, insets),
            Row row => LayoutRow(row, constraints, origin, insets),
            Container container => LayoutContainer(container, constraints, origin, insets),
            Grid grid => LayoutGrid(grid, constraints, origin, insets),
            ListTile tile => LayoutListTile(tile, constraints, origin, insets),
            Form form => LayoutOverlay(form, constraints, origin, insets),
            ScrollView or ListView => LayoutScrollable(widget, constraints, origin, insets),
            Box box => LayoutOverlay(box, constraints, origin, insets),
            Stack stack => LayoutOverlay(stack, constraints, origin, insets),
            ComponentView componentView => LayoutComponentView(
                componentView, constraints, origin, insets),
            Card card => LayoutCard(card, constraints, origin, insets),
            _ => LayoutLeaf(widget, constraints, origin, insets)
        };
    }

}
