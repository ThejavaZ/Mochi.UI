# ADR-0002: Reactive State via UseState

## Status

Accepted

## Context

Mochi needs a state management system that's simple for simple cases and
scalable for complex ones. Options considered:

1. **External state library** (Redux, MobX-style) — adds dependency, complex API
2. **Full signals implementation** — powerful but complex to implement correctly
3. **UseState hook** — simple, familiar from React/Flutter, composable

## Decision

Implement `UseState<T>` as a component-local hook that triggers rebuilds on
value change.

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

## Consequences

### Positive

- Minimal API surface — one method to learn
- No external dependencies
- State is colocated with the UI that uses it
- Automatic rebuild on change via scheduler
- Stable slot ordering ensures consistency across builds

### Negative

- State is lost when component unmounts
- No built-in state persistence
- No cross-component state sharing (requires MVVM or context)
- Hook order must be stable (no conditional UseState)

## Alternatives Considered

1. **Redux-style store** — More complex, better for large apps, but overkill for most UIs
2. **Signals** — More granular reactivity, but harder to implement correctly
3. **INotifyPropertyChanged directly** — Verbose, doesn't compose well

## Exit Criteria

When Mochi needs cross-component state sharing beyond what MVVM provides,
consider adding a context/provider system similar to Flutter's InheritedWidget.
