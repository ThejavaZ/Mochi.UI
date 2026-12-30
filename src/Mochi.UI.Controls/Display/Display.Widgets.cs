using Mochi.UI.Core;

namespace Mochi.UI.Controls;

/// <summary>
/// A text display widget with configurable font properties.
/// </summary>
/// <param name="Value">The text content to display.</param>
/// <param name="FontSize">The font size in pixels. Default is 24.</param>
/// <example>
/// <code>
/// Text("Hello World")
/// Text("Hello", fontSize: 28)
/// Text("Hello").WithFontSize(28).Bold()
/// </code>
/// </example>
public sealed record Text(string Value, double FontSize = 24) : Widget
{
    /// <summary>Gets the font weight. Defaults to <see cref="FontWeight.Normal"/>.</summary>
    public FontWeight Weight { get; init; } = FontWeight.Normal;

    /// <summary>Gets the font slant style. Defaults to <see cref="FontSlant.Normal"/>.</summary>
    public FontSlant Slant { get; init; } = FontSlant.Normal;

    /// <summary>Gets the text color, or null to use the theme default.</summary>
    public UiColor? TextColor { get; init; }

    /// <summary>
    /// Gets the overflow behavior. Defaults to <see cref="TextOverflow.Visible"/>:
    /// text is never silently truncated. Use <see cref="TextOverflow.Ellipsis"/>
    /// explicitly to trim with "..." or <see cref="TextOverflow.Clip"/> to cut.
    /// </summary>
    public TextOverflow Overflow { get; init; } = TextOverflow.Visible;

    /// <summary>Gets the maximum number of lines to display, or null for unlimited.</summary>
    public int? MaxLines { get; init; }
    public TextStyle? Typography { get; init; }

    /// <summary>Creates a copy with the specified font size.</summary>
    public Text WithFontSize(double size) => this with { FontSize = size };

    /// <summary>Creates a copy with the specified font weight.</summary>
    public Text WithWeight(FontWeight weight) => this with { Weight = weight };

    /// <summary>Creates a copy with the specified font slant.</summary>
    public Text WithSlant(FontSlant slant) => this with { Slant = slant };

    /// <summary>Creates a copy with the specified text color.</summary>
    public Text WithTextColor(UiColor color) => this with { TextColor = color };

    /// <summary>Creates a copy with the specified overflow behavior.</summary>
    public Text WithOverflow(TextOverflow overflow) => this with { Overflow = overflow };

    /// <summary>Creates a copy with the specified maximum lines.</summary>
    public Text WithMaxLines(int lines) => this with { MaxLines = lines };

    public Text WithTextStyle(TextStyle style) => this with { Typography = style };

    public Text WithTextAlignment(TextAlignment alignment) =>
        this with { Typography = (Typography ?? TextStyle.Default) with { Alignment = alignment } };

    public Text WithLetterSpacing(double spacing) =>
        this with { Typography = (Typography ?? TextStyle.Default) with { LetterSpacing = spacing } };

    public Text WithLineHeight(double height) =>
        height > 0
            ? this with { Typography = (Typography ?? TextStyle.Default) with { LineHeight = height } }
            : throw new ArgumentOutOfRangeException(nameof(height));
}

public sealed record TextStyle
{
    public static TextStyle Default { get; } = new();

    public double? FontSize { get; init; }
    public FontWeight? Weight { get; init; }
    public FontSlant? Slant { get; init; }
    public UiColor? Foreground { get; init; }
    public ThemeRole? ForegroundRole { get; init; }
    public TextAlignment Alignment { get; init; } = TextAlignment.Start;
    public double? LetterSpacing { get; init; }
    public double? LineHeight { get; init; }
    public string? FontFamily { get; init; }
    public bool Underline { get; init; }
    public bool Strikethrough { get; init; }
    public TextTransform Transform { get; init; } = TextTransform.None;
    public bool Selectable { get; init; }
}

public enum TextAlignment
{
    Start,
    Center,
    End
}

public enum TextTransform
{
    None,
    Uppercase,
    Lowercase
}

/// <summary>
/// Displays a single icon.
/// </summary>
/// <param name="Kind">The icon kind to display.</param>
/// <param name="Size">The icon size in pixels. Default is 24.</param>
public sealed record Icon(IconKind Kind, double Size = 24) : Widget;

/// <summary>
/// A clickable icon button.
/// </summary>
/// <param name="Kind">The icon kind to display.</param>
/// <param name="OnClick">Callback invoked when the button is clicked.</param>
/// <param name="Size">The button size in pixels. Default is 40.</param>
public sealed record IconButton(
    IconKind Kind,
    Action OnClick,
    double Size = 40) : Widget;

/// <summary>
/// Displays an image from a file path.
/// </summary>
/// <param name="Source">The image file path.</param>
/// <param name="Width">The image width in pixels, or 0 for auto.</param>
/// <param name="Height">The image height in pixels, or 0 for auto.</param>
public sealed record Image(string Source, double Width = 0, double Height = 0) : Widget;

/// <summary>
/// A horizontal divider line.
/// </summary>
/// <param name="Thickness">The line thickness in pixels. Default is 1.</param>
public sealed record Divider(double Thickness = 1) : Widget;

/// <summary>
/// A statistics display card showing a metric value and change indicator.
/// </summary>
/// <param name="Label">The metric label.</param>
/// <param name="Value">The metric value to display.</param>
/// <param name="Change">Change indicator (e.g. "+12%", "-2%").</param>
public sealed record StatCard(string Label, string Value, string Change) : Widget;
