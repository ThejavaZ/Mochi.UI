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
            Text text => MeasureText(text, constraints),
            Button button => new Size(
                Math.Max(80, button.Label.Length * 8 + 32),
                40),
            TextField field => new Size(
                240,
                40 +
                (string.IsNullOrWhiteSpace(field.Label) ? 0 : 18) +
                (string.IsNullOrWhiteSpace(field.ErrorText ?? field.HelperText) ? 0 : 16)),
            PasswordField field => new Size(
                240,
                40 +
                (string.IsNullOrWhiteSpace(field.Label) ? 0 : 18) +
                (string.IsNullOrWhiteSpace(field.ErrorText ?? field.HelperText) ? 0 : 16)),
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
            Switch @switch => new Size(
                44 + (string.IsNullOrEmpty(@switch.Label)
                    ? 0
                    : @switch.Label.Length * 8 + 12),
                24),
            Checkbox checkbox => new Size(
                Math.Max(160, checkbox.Label.Length * 8 + 40),
                24),
            RadioButton radio => new Size(
                Math.Max(160, radio.Label.Length * 8 + 40),
                24),
            Alert => new Size(200, 40),
            Divider divider => new Size(
                double.IsFinite(constraints.MaxWidth)
                    ? constraints.MaxWidth
                    : 200,
                divider.Thickness),
            Spacer spacer => new Size(spacer.Width, spacer.Height),
            _ => Size.Zero
        };

    /// <summary>
    /// Conservative text estimate so containers reserve enough width for
    /// centered/bold/uppercase text. Underestimating here is what previously
    /// caused "CURRENT COUNT" to be clipped inside its Card.
    /// </summary>
    private static Size MeasureText(Text text, Constraints constraints)
    {
        // Visible (wrapping) text fills the width offered by its parent; the
        // renderer assigns that width with TextWrapping=Wrap so long labels
        // never escape the parent's content box or get silently clipped.
        if (text.Overflow == TextOverflow.Visible &&
            double.IsFinite(constraints.MaxWidth))
        {
            return new Size(constraints.MaxWidth, text.FontSize * 1.35);
        }

        var factor = text.Weight is FontWeight.Bold or FontWeight.ExtraBold or FontWeight.SemiBold
            ? 0.72
            : 0.62;
        var hasUpper = text.Value.Any(char.IsUpper) ? 1.10 : 1.0;
        var width = text.Value.Length * text.FontSize * factor * hasUpper;
        var lines = Math.Max(1, text.MaxLines ?? 1);
        return new Size(width, text.FontSize * 1.35 * lines);
    }
}
