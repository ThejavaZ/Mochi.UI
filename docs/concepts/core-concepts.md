# Core Concepts

Understanding Mochi's core building blocks.

## Widget

A `Widget` is an immutable description of a piece of UI. Widgets are created
descriptively and can be regenerated on every build.

```csharp
public abstract record Widget
{
    public Modifier Layout { get; init; }
    public string? Key { get; init; }
}
```

### Key Characteristics

- **Immutable** — Widgets don't change after creation
- **Descriptive** — They describe what to show, not how to draw it
- **Cheap to create** — Creating widgets is fast
- **Disposable** — They're rebuilt on every state change

### Widget Types

```csharp
Text("Hello")           // Content
Button("Click", OnClick) // Interactive
Column(child1, child2)   // Layout
Card(child1)             // Surface
```

## Component

A `Component` is a reusable unit of UI with local state. It extends `Widget`
and overrides `Build()` to describe its appearance.

```csharp
public abstract class Component
{
    public abstract Widget Build();
    protected State<T> UseState<T>(T initialValue);
}
```

### Lifecycle

```text
Mount → Build → Update → Build → ... → Unmount
```

1. **Mount** — Component is added to the tree
2. **Build** — `Build()` is called to describe appearance
3. **Update** — State changes trigger rebuilds
4. **Unmount** — Component is removed from the tree

### Example

```csharp
public sealed class CounterPage : Component
{
    public override Widget Build()
    {
        var count = UseState(0);
        return Text($"Count: {count.Value}");
    }
}
```

## Element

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

### Why Elements Exist

Without elements, every rebuild would destroy and recreate the entire UI.
Elements allow Mochi to update only what changed:

```text
Build #1: Text("Hello") → Element A → TextBlock A
Build #2: Text("World") → Element A (updated) → TextBlock A (updated text)
```

## Modifier

A `Modifier` configures layout, size, and alignment for a widget.

```csharp
public sealed record Modifier
{
    public EdgeInsets Insets { get; init; }
    public bool FillMaxWidth { get; init; }
    public double FlexWeight { get; init; }
    public MainAxisAlignment MainAxis { get; init; }
}
```

### Fluent API

```csharp
Modifier.Empty
    .FillMaxSize()      // Fill parent
    .Padding(24)        // Add padding
    .Center();          // Center content
```

### Immutable

Modifiers create new instances:

```csharp
var m1 = Modifier.Empty.Padding(24);
var m2 = m1.Center();  // m1 unchanged, m2 has padding + center
```

## State

`State<T>` is a reactive container that triggers UI updates when changed.

```csharp
public sealed class State<T>
{
    public T Value { get; set; }
}
```

### How It Works

```csharp
var count = UseState(0);  // Create state
count.Value = 5;          // Change triggers UI update
```

### Rules

1. Call `UseState` in `Build()`, not outside
2. Call order must be stable across builds
3. Each `UseState` creates a separate slot

## Relationships

```text
Component
  ├── Build() returns Widget tree
  ├── UseState() creates State<T>
  └── Mounted as Element in ElementTree

Widget
  ├── Describes UI (immutable)
  ├── Has Modifier for layout
  └── Can have children

Element
  ├── Persistent instance
  ├── Maps to Widget
  └── Has native control in renderer

Modifier
  ├── Configures layout
  ├── Immutable (with expressions)
  └── Applied during layout pass
```
