# Reactive Model

How Mochi's reactive state management works internally.

## Overview

Mochi uses a unidirectional data flow:

```text
User Action → State Change → UI Update → Render
```

## The Update Cycle

```text
1. State changes (count.Value = 5)
2. State triggers Invalidated event
3. UpdateScheduler receives the invalidation
4. Scheduler batches multiple invalidations
5. Component.Rebuild() is called
6. Build() generates new Widget tree
7. ElementTree reconciles old vs new widgets
8. Only changed Elements are updated
9. Renderer updates native controls
10. UI is displayed
```

## UseState Internals

### Slot Management

```csharp
public abstract class Component
{
    private readonly List<object> _states = [];
    private int _stateCursor;

    protected State<T> UseState<T>(T initialValue)
    {
        var index = _stateCursor++;

        if (index == _states.Count)
        {
            _states.Add(new State<T>(initialValue, RequestRebuild));
        }

        return (State<T>)_states[index];
    }
}
```

### Stable Ordering

State slots are indexed by call order:

```csharp
public override Widget Build()
{
    var a = UseState(0);  // Slot 0
    var b = UseState(""); // Slot 1
    var c = UseState(false); // Slot 2
    // ...
}
```

**Important:** Call order must be identical on every build. Don't put
`UseState` inside conditionals.

```csharp
// Wrong — unstable order
if (condition)
    var a = UseState(0);
var b = UseState("");

// Correct — stable order
var a = UseState(0);
var b = UseState("");
```

## Scheduler

The `UpdateScheduler` batches invalidations:

```csharp
public sealed class UpdateScheduler(Action<Action> post)
{
    private Action? _pending;
    private bool _scheduled;

    public void Schedule(Action update)
    {
        _pending = update;
        if (_scheduled) return;
        _scheduled = true;
        post(Run);  // Post to UI thread
    }

    private void Run()
    {
        var update = _pending;
        _pending = null;
        _scheduled = false;
        update?.Invoke();
    }
}
```

### Why Batch?

```csharp
count.Value = 1;    // Schedule rebuild
name.Value = "Hi";  // Schedule rebuild (batched)
active.Value = true; // Schedule rebuild (batched)
// Only ONE rebuild happens
```

## Reconciliation

When a component rebuilds, Mochi compares old and new widget trees.

### Algorithm

```text
For each child:
  1. If types differ → destroy old, create new
  2. If keys match → reuse element, update widget
  3. If no keys → match by position
  4. If extra old elements → unmount them
  5. If extra new elements → create them
```

### Example

```text
Old: [Text("A"), Button("X"), Text("B")]
New: [Text("A"), Text("B"), Button("X")]

With keys:
  Text("A") → reuse (key="a")
  Button("X") → reuse (key="x"), move to position 2
  Text("B") → reuse (key="b"), move to position 1

Without keys (by position):
  Text("A") → reuse (same type)
  Button("X") → destroy, create Text("B") (type mismatch)
  Text("B") → destroy, create Button("X") (type mismatch)
```

**Best practice:** Use keys for lists that can reorder:

```csharp
items.Value.Select(item =>
    Text(item).WithKey(item))
    .ToArray()
```

## Invalidation Flow

```text
State.Value = newValue
    ↓
Equality check (skip if same)
    ↓
Invalidate() called
    ↓
Component.IsMounted? (skip if unmounted)
    ↓
Invalidated event raised
    ↓
UpdateScheduler.Schedule(Rebuild)
    ↓
Scheduler coalesces multiple calls
    ↓
Dispatcher.UIThread.Post(Run)
    ↓
Run() executes pending rebuild
    ↓
Component.Rebuild() → Build() → new Widget tree
    ↓
ElementTree.Update() → reconcile
    ↓
AvaloniaRenderer.Render() → update native controls
```

## Threading

- **UI Thread** — All widget mutations happen here
- **Scheduler** — Coalesces updates from any thread into UI thread posts
- **Async operations** — Use `async/await` with `ExecuteAsync`

```csharp
// Safe: state change from background thread
await Task.Run(() =>
{
    var data = await FetchData();
    items.Value = data;  // Scheduler posts to UI thread
});
```
