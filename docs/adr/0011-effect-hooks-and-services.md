# ADR-0011: Effect Hooks and Lightweight Services

## Status

Accepted

## Context

ADR-0008 separated `HookContext` from `Component`, giving a clean extension
point for hooks beyond `UseState`. Applications (and ViewModels) still need:

- post-render side effects with cleanup (`UseEffect`),
- non-invalidating persistent references (`UseRef`),
- dependency-keyed memoization (`UseMemo`),
- a lightweight way to register and resolve application services (e.g. HTTP
  clients, theme service, navigation service) without pulling a full DI
  container into the core runtime.

## Decision

Extend `Mochi.UI.Runtime/Hooks/` incrementally, in this order:

1. `UseEffect(Func<Action?> effect, params object?[] dependencies)` — runs after
   a build when dependencies change; the returned cleanup `Action` is invoked
   before the next effect or on `Destroy()`. An `Action` overload is provided
   for effects without cleanup.
2. `UseRef<T>(T initialValue)` — stable reference slot that does **not** call
   `RequestRebuild()` when mutated.
3. `UseMemo<T>(Func<T> compute, params object?[] dependencies)` — recomputes
   only when dependencies change.

Add `Mochi.UI.Runtime/Services/ServiceRegistry.cs`: a small, explicit registry
supporting singleton and transient registrations keyed by type, with
`Component.UseService<T>()` and `ViewModel` injection. No reflection-based DI
container in Core/Runtime. `ThemeManager.Current` (ADR-0007) and
`NavigationController` remain the built-in services.

## Consequences

### Positive
- Effects, refs and memos integrate with the same `HookContext` slot stability
  as `UseState`, avoiding lifecycle leaks.
- Services decouple components and ViewModels from infrastructure (DIP, ADR-0009)
  without new package dependencies.
- Discoverable `Use*` API familiar from React/Compose.

### Negative
- `ServiceRegistry` is deliberately minimal (no scoped lifetimes, no
  open-generic resolution); larger apps can bridge to
  `Microsoft.Extensions.DependencyInjection` at the host layer.
- Effect dependency arrays rely on value equality, like React's `useEffect`.

## Alternatives Considered

1. **Adopt `Microsoft.Extensions.DependencyInjection` in Runtime** — deferred:
   extra dependency weight for the core runtime; can be wired by the host later.
2. **Static service locator everywhere** — rejected: harder to test and violates
   DIP (ADR-0009).

## Exit Criteria

`UseEffect` (with cleanup), `UseRef`, `UseMemo` and `ServiceRegistry` are
implemented with lifecycle tests (cleanup on `Destroy()`, no rebuild on
`UseRef`, memo caching and singleton/transient resolution). ✅ Verified with
221 passing tests.
