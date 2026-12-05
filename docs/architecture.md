# Mochi.UI Architecture

This document describes the internal architecture of Mochi.UI.

## Overview

Mochi follows a layered architecture with clear separation of concerns.
Each layer depends only on the layers below it.

```
┌─────────────────────────────────────────────┐
│            Application Layer                │
│   Components · ViewModels · Themes          │
├─────────────────────────────────────────────┤
│            Declarative UI Layer             │
│   Widgets · Composition · Modifiers         │
├─────────────────────────────────────────────┤
│            State Runtime Layer              │
│   UseState · Effects · Lifecycle            │
├─────────────────────────────────────────────┤
│            UI Runtime Layer                 │
│   Widget Tree → Element Tree → Render Tree  │
├─────────────────────────────────────────────┤
│            Layout Engine Layer              │
│   Constraints · Measure · Arrange           │
├─────────────────────────────────────────────┤
│            Rendering Layer                  │
│   Painter · Text · Images · Shapes          │
├─────────────────────────────────────────────┤
│            Platform Layer                   │
│   Windowing · Input · DPI · Clipboard       │
└─────────────────────────────────────────────┘
```

## Core Concepts

### Widget

A `Widget` is an immutable description of a piece of UI. Widgets are created
descriptively and can be regenerated on every build.

```csharp
public abstract record Widget
{
    public Modifier Layout { get; init; }
    public string? Key { get; init; }
    public virtual IReadOnlyList<Widget> GetChildren() => [];
}
```

### Component

A `Component` is a reusable unit of UI with local state. It extends `Widget`
and overrides `Build()` to describe its appearance.

```csharp
public abstract class Component
{
    public abstract Widget Build();
    protected State<T> UseState<T>(T initialValue);
}
```

### Element

An `Element` is a persistent instance that connects a `Widget` description
to the active tree. Elements maintain identity across rebuilds.

```csharp
public abstract class Element
{
    public Widget Widget { get; }
    public Element? Parent { get; }
    public IList<Element> Children { get; }
    public bool IsMounted { get; }
}
```

### Modifier

A `Modifier` configures layout, size, alignment, and spacing for a widget.

```csharp
public sealed record Modifier
{
    public EdgeInsets Insets { get; init; }
    public bool FillMaxWidth { get; init; }
    public bool FillMaxHeight { get; init; }
    public double FlexWeight { get; init; }
    public MainAxisAlignment MainAxis { get; init; }
    public CrossAxisAlignment CrossAxis { get; init; }
}
```

## State Management

### UseState

`UseState` creates reactive local state within a component. When the value
changes, the component is marked dirty and rebuilt.

```csharp
public sealed class CounterPage : Component
{
    public override Widget Build()
    {
        var count = UseState(0);
        // ...
    }
}
```

**How it works:**

1. `UseState(0)` creates a `State<int>` slot on first build.
2. On subsequent builds, the same slot is returned (stable order).
3. Setting `count.Value` triggers `Invalidate`.
4. `Invalidate` posts an update to the scheduler.
5. The scheduler rebuilds only the affected component.

### Scheduler

The `UpdateScheduler` batches multiple invalidations into a single update
per frame, preventing redundant rebuilds.

```
State change → Scheduler → Single rebuild → Render
```

## Reconciliation

When a component rebuilds, Mochi compares the old and new widget trees
and updates only what changed.

### Element Tree

The `ElementTree` maintains persistent elements that map to widgets:

```csharp
public sealed class ElementTree
{
    public Element? Root { get; }
    public void Mount(Widget widget);
    public void Update(Widget widget);
    public void Unmount();
}
```

### Reconciliation Algorithm

1. **Type matching** — If widget types match, update the existing element.
2. **Key matching** — If widgets have keys, match by key regardless of position.
3. **Position matching** — Fall back to positional matching for unkeyed widgets.
4. **Creation/Deletion** — Create new elements for added widgets, unmount removed ones.

```csharp
private static Element Reconcile(Element? current, Widget next, Element? parent)
{
    if (current is null || current.Widget.GetType() != next.GetType())
    {
        current?.Unmount();
        return CreateElement(next, parent);
    }

    current.Update(next);
    ReconcileChildren(current, next.GetChildren());
    return current;
}
```

## Layout Engine

Mochi has its own constraint-based layout engine, independent of Avalonia.

### Constraints

```csharp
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

### LayoutNode

The layout engine produces a tree of `LayoutNode` objects with computed
bounds:

```csharp
public sealed record LayoutNode(
    Widget Widget,
    Rect Bounds,
    IReadOnlyList<LayoutNode> Children);
```

### Supported Layouts

- **Column** — Vertical stacking with spacing
- **Row** — Horizontal stacking with spacing
- **Box/Stack** — Overlay positioning
- **Scaffold** — Application shell with fixed regions

### Flex Layout

`Expanded` and `Flexible` distribute remaining space:

```csharp
Column(
    Text("Header"),
    Text("Body").WithLayout(Modifier.Empty.Expanded()));
```

## Rendering Pipeline

### Current: Avalonia Backend

The current renderer maps Mochi widgets to Avalonia controls:

```
Widget → Element → Avalonia Control → Skia → Screen
```

The Avalonia backend is isolated in `Mochi.UI.Hosting.Avalonia` and is
designed to be replaceable.

### Future: Own Renderer

The target architecture will have Mochi's own renderer:

```
Widget → Element → RenderObject → Painter → GPU/Software
```

## MVVM Integration

MVVM is optional in Mochi. You can use:

- **Local state** with `UseState` for simple components
- **ViewModels** with `ObservableObject` for complex logic
- **Both** — components with local state that reference ViewModels

```csharp
// Local state only
public sealed class CounterPage : Component
{
    public override Widget Build()
    {
        var count = UseState(0);
        return Text($"Count: {count.Value}");
    }
}

// MVVM
public sealed class LoginViewModel : ViewModel
{
    [ObservableProperty]
    private string _email = "";
}
```

## Navigation

Navigation is managed by `NavigationController`:

```csharp
var nav = new NavigationController();
nav.Register(new RouteDefinition("/", HomePage));
nav.Register(new RouteDefinition("/details/{id}", DetailsPage));
nav.Push("/details/42");
```

Features:

- Route parameters (`{id}`)
- Query parameters (`?key=value`)
- Nested routes (`Group`)
- Route guards (`CanActivate`)
- Transitions (Fade, Slide, Scale)
- Stack persistence
- Deep links

## Threading Model

- **UI Thread** — All widget mutations happen on the UI thread.
- **Scheduler** — Coalesces updates from any thread into UI thread posts.
- **Async operations** — Use `async/await` with `ExecuteAsync` in ViewModels.

## Design Principles

1. **C# First** — No XAML, no markup languages.
2. **Declarative by Design** — Describe what, not how.
3. **Composition over Configuration** — Build complex UIs from simple parts.
4. **Developer Experience** — Fast feedback, minimal boilerplate.
5. **Progressive Complexity** — Simple to start, powerful to grow.
