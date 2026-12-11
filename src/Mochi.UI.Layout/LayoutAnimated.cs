using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Runtime;

namespace Mochi.UI.Layout;

public static partial class LayoutEngine
{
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

}
