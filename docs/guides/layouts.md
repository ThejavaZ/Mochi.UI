# Layouts

Mochi provides a constraint-based layout system with composable layout widgets.

## Layout Widgets

### Column

Arranges children vertically:

```csharp
Column(
    Text("First"),
    Text("Second"),
    Text("Third"));
```

### Row

Arranges children horizontally:

```csharp
Row(
    Text("Left"),
    Spacer(16),
    Text("Right"));
```

### Box / Stack

Positions children overlaid:

```csharp
Box(
    backgroundImage,
    foregroundContent);
```

### Spacer

Adds empty space:

```csharp
Spacer(16)      // Horizontal gap
Spacer(0, 24)   // Vertical gap
```

## Modifiers

Modifiers configure layout, size, and alignment.

### Padding

```csharp
Column(
    Modifier.Empty.Padding(24),
    Text("With padding"));

// Different horizontal/vertical
Column(
    Modifier.Empty.Padding(16, 8),
    Text("Mixed padding"));
```

### Fill

```csharp
// Fill parent in both dimensions
Column(
    Modifier.Empty.FillMaxSize(),
    Text("Full size"));

// Fill only width
Column(
    Modifier.Empty.FillMaxWidthOfParent(),
    Text("Full width"));
```

### Size

```csharp
Text("Fixed").WithLayout(Modifier.Empty.Width(200))
Text("Fixed").WithLayout(Modifier.Empty.Height(100))
```

### Min/Max Size

```csharp
Text("Bounded").WithLayout(
    Modifier.Empty
        .MinWidth(100)
        .MaxWidth(400));
```

### Center

```csharp
Column(
    Modifier.Empty
        .FillMaxSize()
        .Center(),
    Text("Centered"));
```

## Flex Layout

### Expanded

Takes all remaining space:

```csharp
Column(
    Text("Header"),
    Text("Body").WithLayout(Modifier.Empty.Expanded()),
    Text("Footer"));
```

### Flexible

Takes a proportional share of remaining space:

```csharp
Column(
    Text("Sidebar").WithLayout(Modifier.Empty.Flexible(1)),
    Text("Content").WithLayout(Modifier.Empty.Flexible(3)));
```

## Alignment

### Main Axis Alignment

Controls alignment along the primary axis:

```csharp
Column(
    Modifier.Empty
        .FillMaxHeight()
        .Align(
            MainAxisAlignment.Center,  // Start, Center, End, SpaceBetween, SpaceAround, SpaceEvenly
            CrossAxisAlignment.Start),
    Text("Vertically centered"));
```

### Cross Axis Alignment

Controls alignment along the secondary axis:

```csharp
Row(
    Modifier.Empty.Align(
        MainAxisAlignment.Start,
        CrossAxisAlignment.Center),  // Start, Center, End, Stretch
    Text("Centered vertically"));
```

## Nested Layouts

Combine layouts for complex UIs:

```csharp
Column(
    Row(
        Text("Title"),
        Spacer(16),
        Text("Subtitle")),
    Divider(),
    Column(
        Modifier.Empty.Padding(16),
        Text("Content")));
```

## Responsive Layout

### Adaptive Navigation

```csharp
AdaptiveNavigation(
    selectedIndex,
    breakpoint: 700,  // Below 700px = mobile layout
    OnChanged,
    "Home", "Settings");
```

### Fill with Constraints

```csharp
Column(
    Modifier.Empty
        .FillMaxSize()
        .Padding(24),
    Text("Responsive content"));
```

## Complete Example

```csharp
public sealed class DashboardPage : Component
{
    public override Widget Build() =>
        Column(
            Modifier.Empty.FillMaxSize(),
            // Header
            Row(
                Modifier.Empty.Padding(16),
                Text("Dashboard", 24),
                Spacer(16),
                Text("Settings", 16)),
            Divider(),
            // Content
            Column(
                Modifier.Empty
                    .FillMaxSize()
                    .Padding(16),
                Row(
                    Card(Text("Stats A")),
                    Spacer(16),
                    Card(Text("Stats B"))),
                Spacer(16),
                Card(
                    Text("Chart", 18),
                    Divider(),
                    Text("Chart content"))));
}
```
