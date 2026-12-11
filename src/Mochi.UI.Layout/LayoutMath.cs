using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Runtime;

namespace Mochi.UI.Layout;

public static partial class LayoutEngine
{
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
