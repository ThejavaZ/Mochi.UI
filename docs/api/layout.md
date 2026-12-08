# Layout API

## Constraints

Measurement constraints for layout.

```csharp
public readonly record struct Constraints(
    double MinWidth,
    double MaxWidth,
    double MinHeight,
    double MaxHeight)
{
    public Size Smallest { get; }
    public Size Biggest { get; }
    public Size Constrain(Size size);
    public Constraints Tighten(Size? size = null);
}
```

## LayoutEngine

Computes layout for widget trees.

```csharp
public static class LayoutEngine
{
    public static LayoutNode Layout(Widget widget, Constraints constraints);
}
```

## LayoutNode

Positioned layout result.

```csharp
public sealed record LayoutNode(
    Widget Widget,
    Rect Bounds,
    IReadOnlyList<LayoutNode> Children);
```

## Flex Layout

### Expanded

Takes all remaining space:

```csharp
Text("Body").WithLayout(Modifier.Empty.Expanded())
```

### Flexible

Takes proportional share:

```csharp
Text("Sidebar").WithLayout(Modifier.Empty.Flexible(1));
Text("Content").WithLayout(Modifier.Empty.Flexible(3));
```

## Modifiers

### Size

```csharp
Modifier.Empty.Width(200)
Modifier.Empty.Height(100)
Modifier.Empty.MinWidth(100)
Modifier.Empty.MaxWidth(400)
```

### Fill

```csharp
Modifier.Empty.FillMaxSize()
Modifier.Empty.FillMaxWidthOfParent()
Modifier.Empty.FillMaxHeightOfParent()
```

### Padding

```csharp
Modifier.Empty.Padding(24)
Modifier.Empty.Padding(16, 8)
```

### Alignment

```csharp
Modifier.Empty.Align(
    MainAxisAlignment.Center,
    CrossAxisAlignment.Center)
```

### Available Values

**MainAxisAlignment:** `Start`, `Center`, `End`, `SpaceBetween`, `SpaceAround`, `SpaceEvenly`

**CrossAxisAlignment:** `Start`, `Center`, `End`, `Stretch`
