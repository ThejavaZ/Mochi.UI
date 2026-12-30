namespace Mochi.UI.Core;

/// <summary>Immutable description of a piece of UI.</summary>
public abstract record Widget
{
    public Modifier Layout { get; init; } = Modifier.Empty;
    public WidgetStyle? Style { get; init; }
    public string? Key { get; init; }
    public AccessibilityInfo Accessibility { get; init; } = new();

    public virtual IReadOnlyList<Widget> GetChildren() => [];

    public Widget WithKey(string key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        return this with { Key = key };
    }

    public Widget WithLayout(Modifier modifier) => this with { Layout = modifier };

    public Widget WithStyle(WidgetStyle style) => this with { Style = style };

    public Widget WithBackground(UiColor color) =>
        WithStyle((Style ?? WidgetStyle.Default) with { Background = color });

    public Widget WithForeground(UiColor color) =>
        WithStyle((Style ?? WidgetStyle.Default) with { Foreground = color });

    public Widget WithAccessibilityLabel(string label) =>
        this with { Accessibility = Accessibility.WithLabel(label) };

    public Widget WithHint(string hint) =>
        this with { Accessibility = Accessibility.WithHint(hint) };

    public Widget AsLiveRegion(LivePoliteness politeness = LivePoliteness.Polite) =>
        this with { Accessibility = Accessibility.AsLiveRegion(politeness) };
}

public sealed record WidgetStyle
{
    public static WidgetStyle Default { get; } = new();

    public UiColor? Background { get; init; }
    public UiColor? Foreground { get; init; }
    public UiColor? BorderColor { get; init; }
    public ThemeRole? BackgroundRole { get; init; }
    public ThemeRole? ForegroundRole { get; init; }
    public ThemeRole? BorderRole { get; init; }
    public double? BorderThickness { get; init; }
    public double? CornerRadius { get; init; }
    public double Opacity { get; init; } = 1;

    public WidgetStyle WithOpacity(double opacity) =>
        opacity is >= 0 and <= 1
            ? this with { Opacity = opacity }
            : throw new ArgumentOutOfRangeException(nameof(opacity));
}

public enum ThemeRole
{
    Primary,
    Surface,
    Background,
    OnSurface,
    MutedText,
    Border,
    Error,
    Success
}

public sealed record EdgeInsets(double Left, double Top, double Right, double Bottom)
{
    public static EdgeInsets Uniform(double value) => new(value, value, value, value);
}

public enum LayoutAlignment
{
    Start,
    Center,
    End,
    Stretch
}

public enum MainAxisAlignment
{
    Start,
    Center,
    End,
    SpaceBetween,
    SpaceAround,
    SpaceEvenly
}

public enum CrossAxisAlignment
{
    Start,
    Center,
    End,
    Stretch
}

public sealed record Modifier
{
    public static Modifier Empty { get; } = new();

    public EdgeInsets Insets { get; init; } = EdgeInsets.Uniform(0);
    public bool FillMaxWidth { get; init; }
    public bool FillMaxHeight { get; init; }
    public double FlexWeight { get; init; }
    public double? FixedWidth { get; init; }
    public double? FixedHeight { get; init; }
    public double? MinimumWidth { get; init; }
    public double? MaximumWidth { get; init; }
    public double? MinimumHeight { get; init; }
    public double? MaximumHeight { get; init; }
    public MainAxisAlignment MainAxis { get; init; } = MainAxisAlignment.Start;
    public CrossAxisAlignment CrossAxis { get; init; } = CrossAxisAlignment.Start;
    public LayoutAlignment HorizontalAlignment { get; init; } = LayoutAlignment.Start;
    public LayoutAlignment VerticalAlignment { get; init; } = LayoutAlignment.Start;

    public Modifier Padding(double value) => this with { Insets = EdgeInsets.Uniform(value) };

    public Modifier Padding(double horizontal, double vertical) =>
        this with { Insets = new EdgeInsets(horizontal, vertical, horizontal, vertical) };

    public Modifier FillMaxWidthOfParent() => this with { FillMaxWidth = true };

    public Modifier FillMaxHeightOfParent() => this with { FillMaxHeight = true };

    public Modifier FillMaxSize() => this with { FillMaxWidth = true, FillMaxHeight = true };

    public Modifier Expanded() => this with { FlexWeight = 1 };

    public Modifier Flexible(double weight) =>
        weight > 0
            ? this with { FlexWeight = weight }
            : throw new ArgumentOutOfRangeException(nameof(weight));

    public Modifier Width(double value) => value >= 0
        ? this with { FixedWidth = value }
        : throw new ArgumentOutOfRangeException(nameof(value));

    public Modifier Height(double value) => value >= 0
        ? this with { FixedHeight = value }
        : throw new ArgumentOutOfRangeException(nameof(value));

    public Modifier MinWidth(double value) => value >= 0
        ? this with { MinimumWidth = value }
        : throw new ArgumentOutOfRangeException(nameof(value));

    public Modifier MaxWidth(double value) => value >= 0
        ? this with { MaximumWidth = value }
        : throw new ArgumentOutOfRangeException(nameof(value));

    public Modifier MinHeight(double value) => value >= 0
        ? this with { MinimumHeight = value }
        : throw new ArgumentOutOfRangeException(nameof(value));

    public Modifier MaxHeight(double value) => value >= 0
        ? this with { MaximumHeight = value }
        : throw new ArgumentOutOfRangeException(nameof(value));

    public Modifier Align(
        MainAxisAlignment mainAxis,
        CrossAxisAlignment crossAxis) =>
        this with { MainAxis = mainAxis, CrossAxis = crossAxis };

    public Modifier Center() => this with
    {
        HorizontalAlignment = LayoutAlignment.Center,
        VerticalAlignment = LayoutAlignment.Center
    };
}

/// <summary>Runtime identity for a mounted widget. Kept intentionally small for the MVP.</summary>
public abstract class Element
{
    public Widget Widget { get; private set; } = null!;
    public Element? Parent { get; private set; }
    public IList<Element> Children { get; } = [];
    public bool IsMounted { get; private set; }

    public void Mount(Widget widget, Element? parent = null)
    {
        Widget = widget;
        Parent = parent;
        IsMounted = true;
    }

    public virtual void Update(Widget widget)
    {
        if (!IsMounted)
        {
            throw new InvalidOperationException("An unmounted element cannot be updated.");
        }

        Widget = widget;
    }

    public virtual void Unmount()
    {
        foreach (var child in Children)
        {
            child.Unmount();
        }

        Children.Clear();
        Parent = null;
        IsMounted = false;
    }
}
