using Avalonia;
using AControls = global::Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Mochi.UI.Controls;
using Mochi.UI.Core;
using MochiButton = Mochi.UI.Controls.Button;
using AFontWeight = global::Avalonia.Media.FontWeight;
using MFontWeight = Mochi.UI.Controls.FontWeight;

namespace Mochi.UI.Hosting.Avalonia;

internal sealed partial class AvaloniaRenderer
{
    private static AControls.StackPanel CreatePanel(Orientation orientation) =>
        new()
        {
            Orientation = orientation,
            Spacing = 12
        };

    private SolidColorBrush Brush(UiColor color) =>
        new(Color.FromArgb(color.Alpha, color.Red, color.Green, color.Blue));

    private static string Glyph(IconKind kind) =>
        kind switch
        {
            IconKind.Add => "+",
            IconKind.Close => "×",
            IconKind.Menu => "≡",
            IconKind.Settings => "⚙",
            IconKind.Visibility => "◉",
            IconKind.VisibilityOff => "⊘",
            IconKind.Home => "⌂",
            IconKind.Search => "⌕",
            IconKind.ArrowBack => "‹",
            IconKind.More => "⋯",
            _ => "?"
        };

    private static Bitmap? LoadBitmap(string source)
    {
        try
        {
            return File.Exists(source)
                ? new Bitmap(source)
                : null;
        }
        catch (Exception)
        {
            return null;
        }
    }

    private static AControls.Control ApplyModifier(
        AControls.Control control,
        Modifier modifier)
    {
        ApplyModifierProperties(control, modifier);

        var padding = modifier.Insets;
        if (padding is { Left: 0, Top: 0, Right: 0, Bottom: 0 })
        {
            return control;
        }

        return new AControls.Border
        {
            Padding = new Thickness(padding.Left, padding.Top, padding.Right, padding.Bottom),
            Child = control,
            HorizontalAlignment = control.HorizontalAlignment,
            VerticalAlignment = control.VerticalAlignment
        };
    }

    private static void UpdateModifier(AControls.Control control, Modifier modifier)
    {
        ApplyModifierProperties(control, modifier);

        if (control is AControls.Border border)
        {
            var padding = modifier.Insets;
            border.Padding = new Thickness(padding.Left, padding.Top, padding.Right, padding.Bottom);
        }
    }

    private static void ApplyButtonVariant(
        AControls.Button button,
        ButtonVariant variant,
        bool isEnabled)
    {
        if (!isEnabled)
        {
            button.Background = Brushes.Gray;
            button.Foreground = Brushes.DarkGray;
            return;
        }

        switch (variant)
        {
            case ButtonVariant.Primary:
                button.Background = new SolidColorBrush(Color.FromRgb(45, 93, 171));
                button.Foreground = Brushes.White;
                break;
            case ButtonVariant.Secondary:
                button.Background = new SolidColorBrush(Color.FromRgb(230, 230, 235));
                button.Foreground = new SolidColorBrush(Color.FromRgb(45, 93, 171));
                break;
            case ButtonVariant.Danger:
                button.Background = new SolidColorBrush(Color.FromRgb(180, 45, 45));
                button.Foreground = Brushes.White;
                break;
            case ButtonVariant.Ghost:
                button.Background = Brushes.Transparent;
                button.Foreground = new SolidColorBrush(Color.FromRgb(45, 93, 171));
                break;
        }
    }

    private static void ApplyModifierProperties(AControls.Control control, Modifier modifier)
    {
        control.HorizontalAlignment = ToHorizontalAlignment(modifier.HorizontalAlignment);
        control.VerticalAlignment = ToVerticalAlignment(modifier.VerticalAlignment);

        if (modifier.FillMaxWidth)
        {
            control.HorizontalAlignment = HorizontalAlignment.Stretch;
        }

        if (modifier.FillMaxHeight)
        {
            control.VerticalAlignment = VerticalAlignment.Stretch;
        }
    }

    private static AControls.Control GetNativeControl(AControls.Control control) =>
        control is AControls.Border { Child: not null } border
            ? border.Child
            : control;

    private static bool HasWrapper(AControls.Control control) =>
        control is AControls.Border { Child: not null };

    private static bool NeedsWrapper(Widget widget)
    {
        var padding = widget.Layout.Insets;
        return padding is not { Left: 0, Top: 0, Right: 0, Bottom: 0 };
    }

    private static HorizontalAlignment ToHorizontalAlignment(LayoutAlignment alignment) =>
        alignment switch
        {
            LayoutAlignment.Center => HorizontalAlignment.Center,
            LayoutAlignment.End => HorizontalAlignment.Right,
            LayoutAlignment.Stretch => HorizontalAlignment.Stretch,
            _ => HorizontalAlignment.Left
        };

    private static VerticalAlignment ToVerticalAlignment(LayoutAlignment alignment) =>
        alignment switch
        {
            LayoutAlignment.Center => VerticalAlignment.Center,
            LayoutAlignment.End => VerticalAlignment.Bottom,
            LayoutAlignment.Stretch => VerticalAlignment.Stretch,
            _ => VerticalAlignment.Top
        };
}
