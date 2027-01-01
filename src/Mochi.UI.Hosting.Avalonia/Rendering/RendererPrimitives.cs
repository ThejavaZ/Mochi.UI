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

    private void ApplyWidgetStyle(Widget widget, AControls.Control control)
    {
        var style = widget.Style;
        if (style is null)
        {
            return;
        }

        if (widget is TextField &&
            control is AControls.Border { Child: AControls.StackPanel { Children.Count: 3 } panel } &&
            panel.Children[1] is AControls.TextBox innerBox)
        {
            ((AControls.Border)control).Background = null;
            ApplyStyleValues(style, widget, innerBox);
            return;
        }

        if (widget is PasswordField &&
            control is AControls.Border { Child: AControls.StackPanel { Children.Count: 3 } passwordPanel } &&
            passwordPanel.Children[1] is AControls.Border inputRow)
        {
            ((AControls.Border)control).Background = null;
            ApplyStyleValues(style, widget, inputRow);
            if (inputRow.Child is AControls.Grid { Children.Count: > 0 } rowGrid &&
                rowGrid.Children[0] is AControls.TextBox passwordBox &&
                ResolveStyleColor(style.Foreground, style.ForegroundRole) is { } foreground)
            {
                passwordBox.Foreground = Brush(foreground);
            }

            return;
        }

        ApplyStyleValues(style, widget, control);
    }

    private void ApplyStyleValues(WidgetStyle style, Widget widget, AControls.Control control)
    {

        if (ResolveStyleColor(style.Background, style.BackgroundRole) is { } background)
        {
            switch (control)
            {
                case AControls.Border border:
                    border.Background = Brush(background);
                    break;
                case AControls.Panel panel:
                    panel.Background = Brush(background);
                    break;
                case AControls.Button button:
                    button.Background = Brush(background);
                    break;
            }
        }

        var textHasOwnForeground = widget is Text text &&
            (text.TextColor is not null ||
             text.Typography?.Foreground is not null ||
             text.Typography?.ForegroundRole is not null);

        if (ResolveStyleColor(style.Foreground, style.ForegroundRole) is { } foreground &&
            !textHasOwnForeground)
        {
            switch (control)
            {
                case AControls.TextBlock styledText:
                    styledText.Foreground = Brush(foreground);
                    break;
                case AControls.Button button:
                    button.Foreground = Brush(foreground);
                    break;
                case AControls.ContentControl content:
                    content.Foreground = Brush(foreground);
                    break;
            }
        }

        if (ResolveStyleColor(style.BorderColor, style.BorderRole) is { } borderColor &&
            control is AControls.Border styledBorder)
        {
            styledBorder.BorderBrush = Brush(borderColor);
        }

        if (style.BorderThickness is { } thickness &&
            control is AControls.Border thicknessBorder)
        {
            thicknessBorder.BorderThickness = new Thickness(thickness);
        }

        if (style.CornerRadius is { } radius &&
            control is AControls.Border radiusBorder)
        {
            radiusBorder.CornerRadius = new CornerRadius(radius);
        }

        control.Opacity = style.Opacity;
    }

    private UiColor? ResolveStyleColor(UiColor? explicitColor, ThemeRole? role) =>
        explicitColor ?? role switch
        {
            ThemeRole.Primary => _theme.Primary,
            ThemeRole.Surface => _theme.Surface,
            ThemeRole.Background => _theme.Background,
            ThemeRole.OnSurface => _theme.Text,
            ThemeRole.MutedText => _theme.MutedText,
            ThemeRole.Border => _theme.Border,
            ThemeRole.Error => _theme.Error,
            ThemeRole.Success => _theme.Success,
            _ => null
        };

    private static AControls.PathIcon CreateIcon(IconKind kind, double size) =>
        new()
        {
            Data = MochiGlyphs.For(kind),
            Width = size,
            Height = size,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };

    private static Bitmap? LoadBitmap(string source)
    {
        try
        {
            var resolved = AssetResolver.Resolve(source);
            if (string.IsNullOrWhiteSpace(resolved))
            {
                return null;
            }

            if (File.Exists(resolved))
            {
                return new Bitmap(resolved);
            }

            var uri = new Uri(resolved, UriKind.RelativeOrAbsolute);
            return uri.IsAbsoluteUri && uri.IsFile
                ? new Bitmap(uri.AbsoluteUri)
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
        // Padding is handled exclusively by LayoutEngine (RemoveInsets).
        // Wrapping the control in a padded Border here would apply padding a
        // second time and break child coordinates owned by the layout.
        ApplyModifierProperties(control, modifier);
        return control;
    }

    private static void UpdateModifier(AControls.Control control, Modifier modifier) =>
        ApplyModifierProperties(control, modifier);

    private void ApplyButtonVariant(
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
                button.Background = Brush(_theme.Primary);
                button.Foreground = Brushes.White;
                break;
            case ButtonVariant.Secondary:
                button.Background = Brush(_theme.Surface);
                button.Foreground = Brush(_theme.Primary);
                break;
            case ButtonVariant.Danger:
                button.Background = Brush(_theme.Error);
                button.Foreground = Brushes.White;
                break;
            case ButtonVariant.Ghost:
                button.Background = Brushes.Transparent;
                button.Foreground = Brush(_theme.Primary);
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

    /// <summary>
    /// Returns the panel that holds a widget's children (e.g. the Canvas inside
    /// a Card's Border). Used only when syncing children — never for
    /// positioning, which must use the registered owner panel.
    /// </summary>
    private static AControls.Control ContentControl(AControls.Control control) =>
        control is AControls.Border { Child: { } child } ? child : control;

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
