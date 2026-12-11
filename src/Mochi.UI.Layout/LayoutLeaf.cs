using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Runtime;

namespace Mochi.UI.Layout;

public static partial class LayoutEngine
{
    private static LayoutNode LayoutLeaf(
        Widget widget,
        Constraints constraints,
        Offset origin,
        EdgeInsets insets)
    {
        var intrinsic = IntrinsicSizing.Measure(widget, constraints);
        var size = constraints.Constrain(new Size(
            intrinsic.Width + insets.Left + insets.Right,
            intrinsic.Height + insets.Top + insets.Bottom));
        size = ApplyFill(widget, constraints, size);

        return new LayoutNode(
            widget,
            new Rect(origin.X, origin.Y, size.Width, size.Height),
            []);
    }

}
