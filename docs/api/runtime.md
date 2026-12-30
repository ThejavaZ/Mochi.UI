# Runtime API

## UseState

Creates or retrieves reactive local state managed by `HookContext`.

```csharp
public State<T> UseState<T>(T initialValue);
```

### Example

```csharp
public override Widget Build()
{
    var count = UseState(0);
    return Text($"Count: {count.Value}");
}
```

### Rules

- Must be called in `Build()`, not outside
- Call order must be stable across builds
- Each call creates a separate slot

## HookContext

Owns the state slots and cursor for a component. Slots are keyed by call order
and preserved across `Rebuild()`; `Destroy()` clears them.

```csharp
public sealed class HookContext
{
    public int SlotCount { get; }
    public int NextIndex();
    public T GetOrCreate<T>(int index, Func<T> create) where T : notnull;
    public void ResetCursor();
    public void Clear();
}
```

## Component Lifecycle

```csharp
public abstract class Component
{
    public bool IsMounted { get; }
    public bool IsAnimating { get; }

    public abstract Widget Build();

    protected virtual void OnMount() { }
    protected virtual void OnUnmount() { }

    public void Mount();
    public void Unmount();   // preserves hooks/state (e.g. tab switching)
    public void Destroy();   // cancels animations, releases hooks/persisted state
    public void RequestRebuild();
}
```

### Lifecycle Events

1. `Mount()` — Component added to tree
2. `Build()` — Called on every rebuild
3. `OnMount()` — Custom mount logic
4. `OnUnmount()` — Custom unmount logic
5. `Unmount()` — Detached from tree; hooks and state are preserved
6. `Destroy()` — Permanent destruction; animations cancelled and hooks cleared

## Scheduler

Batches invalidations into single updates.

```csharp
public sealed class UpdateScheduler(Action<Action> post)
{
    public void Schedule(Action update);
}
```

## ElementTree

Manages persistent element hierarchy.

```csharp
public sealed class ElementTree
{
    public Element? Root { get; }

    public void Mount(Widget widget);
    public void Update(Widget widget);
    public void Unmount();
}
```

## Reconciliation

Updates only what changed between builds.

### Algorithm

1. **Type matching** — Same type → update existing
2. **Key matching** — Match by key regardless of position
3. **Position matching** — Fallback to positional
4. **Create/Delete** — Handle additions and removals

### Best Practice

Use keys for reorderable lists:

```csharp
items.Value.Select(item =>
    Text(item).WithKey(item))
    .ToArray()
```
