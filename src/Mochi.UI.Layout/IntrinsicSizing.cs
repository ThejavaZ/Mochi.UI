using Mochi.UI.Controls;
using Mochi.UI.Core;

namespace Mochi.UI.Layout;

/// <summary>
/// Provides natural sizes for leaf controls before parent constraints and
/// modifiers are applied. Keeping this policy separate makes it possible to
/// improve measurement without changing arrangement algorithms.
/// </summary>
internal static class IntrinsicSizing
{
    public static Size Measure(Widget widget, Constraints constraints) =>
        widget switch
        {
            Text text => new Size(
                text.Value.Length * text.FontSize * 0.55,
                text.FontSize * 1.25),
            Button button => new Size(
                Math.Max(80, button.Label.Length * 8 + 32),
                40),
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
                double.IsFinite(constraints.MaxWidth)
                    ? constraints.MaxWidth
                    : 200,
                divider.Thickness),
            Spacer spacer => new Size(spacer.Width, spacer.Height),
            _ => Size.Zero
        };
}
