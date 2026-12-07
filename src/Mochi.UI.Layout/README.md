# Mochi.UI.Layout

Constraint-based layout engine for Mochi UI.

This package implements Mochi's own layout system, independent of Avalonia or any platform backend.

## Installation

```bash
dotnet add package Mochi.UI.Layout
```

## What's Inside

### Constraints

Every widget is measured within constraints:

```csharp
var constraints = new Constraints(
    minWidth: 100,
    maxWidth: 400,
    minHeight: 40,
    maxHeight: 200);

var size = constraints.Constrain(new Size(500, 10));
// Returns Size(400, 40)

var tight = constraints.Tighten(new Size(200, 80));
// Returns fixed constraints at 200x80
```

### LayoutNode

The layout engine produces a tree of positioned nodes:

```csharp
public sealed record LayoutNode(
    Widget Widget,
    Rect Bounds,
    IReadOnlyList<LayoutNode> Children);
```

### LayoutEngine

Computes layout for a widget tree:

```csharp
var layout = LayoutEngine.Layout(
    Column(Text("Hello"), Text("World")),
    new Constraints(0, 400, 0, 400));

// layout.Bounds       → Size of the column
// layout.Children[0]  → First text position
// layout.Children[1]  → Second text position
```

## Supported Layouts

### Column

Vertical stacking with spacing:

```csharp
Column(
    Text("Header"),
    Text("Body").WithLayout(Modifier.Empty.Expanded()),
    Text("Footer"));
```

### Row

Horizontal stacking:

```csharp
Row(
    Text("Left"),
    Text("Right").WithLayout(Modifier.Empty.Expanded()));
```

### Box / Stack

Overlay positioning:

```csharp
Box(
    Text("Background"),
    Text("Foreground").WithLayout(Modifier.Empty.Center()));
```

### Scaffold

Application shell with fixed regions:

```csharp
Scaffold(
    appBar: AppBar("Title"),
    body: Content(),
    bottomBar: NavigationBar(...));
```

The layout engine computes:
- AppBar height (56px)
- Body area (remaining space)
- Bottom bar height (56px)
- Side rail width (88px on desktop)
- FAB position (bottom-right)
- Drawer overlay
- Dialog centered
- Snackbar at bottom

## Flex Layout

`Expanded` and `Flexible` distribute remaining space:

```csharp
// Body takes all remaining space
Column(
    Text("Header"),
    Text("Body").WithLayout(Modifier.Empty.Expanded()));

// Two children share remaining space equally
Row(
    Text("Left").WithLayout(Modifier.Empty.Expanded()),
    Text("Right").WithLayout(Modifier.Empty.Expanded()));

// Weighted distribution
Column(
    Text("Sidebar").WithLayout(Modifier.Empty.Flexible(1)),
    Text("Content").WithLayout(Modifier.Empty.Flexible(3)));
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
Modifier.Empty.Padding(24)        // All sides
Modifier.Empty.Padding(16, 8)     // Horizontal, vertical
```

### Alignment

```csharp
Modifier.Empty.Align(
    MainAxisAlignment.Center,     // Start, Center, End, SpaceBetween, SpaceAround, SpaceEvenly
    CrossAxisAlignment.Center     // Start, Center, End, Stretch
)
```

## Key Types

| Type | Description |
|------|-------------|
| `Constraints` | Measurement constraints |
| `LayoutNode` | Positioned layout result |
| `LayoutEngine` | Computes layout for widget trees |
| `Size` | Width and height |
| `Offset` | X and Y position |
| `Rect` | Rectangular region |

## Dependencies

- `Mochi.UI.Core`
- `Mochi.UI.Controls`
