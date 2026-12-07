# Mochi.UI.Core

Core primitives and value types for Mochi UI.

This package contains the foundational types that every Mochi application depends on. It has **zero dependencies** on Avalonia or any platform backend.

## Installation

```bash
dotnet add package Mochi.UI.Core
```

## What's Inside

### Widgets

Base types for describing UI:

```csharp
// Immutable widget description
public abstract record Widget
{
    public Modifier Layout { get; init; }
    public string? Key { get; init; }
}
```

### Component

A reusable UI unit with local state:

```csharp
public abstract class Component
{
    public abstract Widget Build();
    protected State<T> UseState<T>(T initialValue);
}
```

### Geometry

Layout primitives:

```csharp
Size(Width, Height)
Offset(X, Y)
Rect(X, Y, Width, Height)
EdgeInsets(Left, Top, Right, Bottom)
Constraints(MinWidth, MaxWidth, MinHeight, MaxHeight)
```

### Modifier

Configures layout, size, and alignment:

```csharp
Modifier.Empty
    .FillMaxSize()
    .Padding(24)
    .Center()
```

### Theme

Design tokens for consistent styling:

```csharp
ThemeData.Default   // Light theme
ThemeData.Dark      // Dark theme

// Custom theme
new ThemeData
{
    Primary = new UiColor(45, 93, 171),
    Surface = new UiColor(255, 255, 255),
    Text = new UiColor(28, 31, 36)
}
```

### Transitions

Navigation transition styles:

```csharp
NavigationTransition.None
NavigationTransition.Fade
NavigationTransition.Slide
NavigationTransition.Scale
```

## Key Types

| Type | Description |
|------|-------------|
| `Widget` | Base type for all UI descriptions |
| `Component` | Reusable UI unit with state |
| `Element` | Persistent runtime instance |
| `Modifier` | Layout configuration |
| `State<T>` | Reactive state container |
| `Size` | Width and height |
| `Offset` | X and Y position |
| `Rect` | Rectangular region |
| `Constraints` | Layout constraints |
| `ThemeData` | Theme design tokens |
| `UiColor` | RGBA color value |

## Dependencies

None. This is the leaf package that everything else depends on.
