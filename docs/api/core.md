# Core API

## Widget

Base type for all UI descriptions.

```csharp
public abstract record Widget
{
    public Modifier Layout { get; init; }
    public string? Key { get; init; }

    public Widget WithKey(string key);
    public Widget WithLayout(Modifier modifier);
    public virtual IReadOnlyList<Widget> GetChildren() => [];
}
```

## Component

Reusable UI unit with local state.

```csharp
public abstract class Component
{
    public event Action? Invalidated;
    public bool IsMounted { get; }

    public abstract Widget Build();

    protected State<T> UseState<T>(T initialValue);
    protected void RequestRebuild();

    public void Mount();
    public void Unmount();
}
```

## State

Reactive state container.

```csharp
public sealed class State<T>
{
    public T Value { get; set; }
}
```

## Modifier

Layout configuration.

```csharp
public sealed record Modifier
{
    public EdgeInsets Insets { get; init; }
    public bool FillMaxWidth { get; init; }
    public bool FillMaxHeight { get; init; }
    public double FlexWeight { get; init; }
    public double? FixedWidth { get; init; }
    public double? FixedHeight { get; init; }
    public MainAxisAlignment MainAxis { get; init; }
    public CrossAxisAlignment CrossAxis { get; init; }

    // Fluent methods
    public Modifier Padding(double value);
    public Modifier Padding(double horizontal, double vertical);
    public Modifier FillMaxSize();
    public Modifier FillMaxWidthOfParent();
    public Modifier FillMaxHeightOfParent();
    public Modifier Center();
    public Modifier Expanded();
    public Modifier Flexible(double weight);
    public Modifier Width(double value);
    public Modifier Height(double value);
    public Modifier Align(MainAxisAlignment main, CrossAxisAlignment cross);
}
```

## Geometry

```csharp
public readonly record struct Size(double Width, double Height);
public readonly record struct Offset(double X, double Y);
public readonly record struct Rect(double X, double Y, double Width, double Height);
public readonly record struct EdgeInsets(double Left, double Top, double Right, double Bottom);

public readonly record struct Constraints(
    double MinWidth,
    double MaxWidth,
    double MinHeight,
    double MaxHeight)
{
    public Size Constrain(Size size);
    public Constraints Tighten(Size? size = null);
}
```

## ThemeData

```csharp
public sealed record ThemeData
{
    public static ThemeData Default { get; }
    public static ThemeData Dark { get; }

    public bool IsDark { get; init; }
    public UiColor Primary { get; init; }
    public UiColor Surface { get; init; }
    public UiColor Background { get; init; }
    public UiColor Text { get; init; }
    public UiColor MutedText { get; init; }
    public UiColor Border { get; init; }
    public UiColor Error { get; init; }
    public UiColor Success { get; init; }
}
```

## UiColor

```csharp
public readonly record struct UiColor(
    byte Red,
    byte Green,
    byte Blue,
    byte Alpha = 255);
```
