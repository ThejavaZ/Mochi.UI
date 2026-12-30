# Mochi.UI.Runtime

Reactive runtime for Mochi UI applications.

This package manages component lifecycle, local state, scheduling, and the persistent element tree with reconciliation.

## Installation

```bash
dotnet add package Mochi.UI.Runtime
```

## What's Inside

### UseState

Creates reactive local state. When the value changes, the UI automatically updates:

```csharp
public sealed class CounterPage : Component
{
    public override Widget Build()
    {
        var count = UseState(0);

        return Column(
            Text($"Count: {count.Value}"),
            Button("Increment", () => count.Value++));
    }
}
```

### Effects, References and Memoization

```csharp
var cache = UseRef(new List<string>());
var total = UseMemo(() => items.Count, items.Count);

UseEffect(() =>
{
    Console.WriteLine("Mounted or dependency changed");
    return () => Console.WriteLine("Cleaned up");
}, route);
```

`UseEffect` runs after a build, cleans up before rerunning and cleans up again
when the component is destroyed. `UseRef` mutations do not trigger rebuilds.

### Services

```csharp
Component.Services.AddSingleton(new ApiClient());
var api = UseService<ApiClient>();
```

`ServiceRegistry` supports explicit singleton and transient registrations.

**How it works:**

1. `UseState(0)` creates a state slot on first build
2. On subsequent builds, the same slot is returned (stable order)
3. Setting `count.Value` triggers invalidation
4. The scheduler batches updates into a single rebuild per frame

### Component Lifecycle

Components have a clear lifecycle:

```csharp
public sealed class MyComponent : Component
{
    protected override void OnMount()
    {
        // Called when the component is added to the tree
    }

    protected override void OnUnmount()
    {
        // Called when the component is removed from the tree
    }

    public override Widget Build()
    {
        // Called on every rebuild
    }
}
```

### Scheduler

The `UpdateScheduler` batches multiple invalidations into a single update:

```text
State change 1 → Scheduler → Single rebuild
State change 2 ↗
State change 3 ↗
```

This prevents redundant rebuilds when multiple state changes happen in the same frame.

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

### Reconciliation

When a component rebuilds, Mochi compares old and new widget trees:

1. **Type matching** — Same widget type → update existing element
2. **Key matching** — Widgets with keys → match by key regardless of position
3. **Position matching** — Fallback to positional matching
4. **Create/Delete** — New elements for added widgets, unmount removed ones

```csharp
// Keyed reconciliation preserves identity across reorder
Text("First").WithKey("first")
Text("Second").WithKey("second")
```

## Key Types

| Type | Description |
|------|-------------|
| `Component` | Base class for UI components with state |
| `State<T>` | Reactive state container |
| `Element` | Persistent runtime instance |
| `ElementTree` | Manages the element hierarchy |
| `UpdateScheduler` | Batches UI updates |

## Dependencies

- `Mochi.UI.Core`
