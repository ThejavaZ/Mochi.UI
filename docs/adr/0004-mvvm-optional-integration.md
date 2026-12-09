# ADR-0004: MVVM as Optional Integration

## Status

Accepted

## Context

Many .NET UI frameworks require MVVM (WPF, MAUI) or make it the only option.
Mochi wants to support both simple component state and full MVVM without
forcing either approach.

## Decision

Make MVVM an optional integration layer:

- `UseState` for simple, local state
- `ObservableObject`/`ViewModel` for complex business logic
- Both can coexist in the same application

```csharp
// Simple: local state only
public sealed class CounterPage : Component
{
    public override Widget Build()
    {
        var count = UseState(0);
        return Text($"Count: {count.Value}");
    }
}

// Complex: MVVM
public sealed class LoginPage : Component
{
    private readonly LoginViewModel _vm = new();

    public LoginPage()
    {
        _vm.PropertyChanged += (_, _) => RequestRebuild();
    }

    public override Widget Build() =>
        TextField(_vm.Email, "Email", v => _vm.Email = v);
}
```

## Consequences

### Positive

- Beginners start with `UseState` — no MVVM learning curve
- Complex apps can adopt MVVM incrementally
- Both patterns are first-class citizens
- No forced architecture

### Negative

- Two ways to do the same thing can confuse newcomers
- MVVM requires manual `PropertyChanged` subscription in components
- Documentation must cover both approaches

## Alternatives Considered

1. **MVVM-only** (WPF style) — Consistent but heavy for simple apps
2. **No MVVM** (Flutter style) — Simple but no standard for business logic
3. **Signals only** — Powerful but unfamiliar to .NET developers

## Exit Criteria

When a unified binding system is implemented that automatically connects
ViewModel properties to widgets, consider deprecating the manual
`PropertyChanged` subscription pattern.
