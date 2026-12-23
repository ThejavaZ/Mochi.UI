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
            Card card => LayoutCard(card, constraints, origin, insets),
            _ => LayoutLeaf(widget, inner, origin, insets)
        };
    }

}
