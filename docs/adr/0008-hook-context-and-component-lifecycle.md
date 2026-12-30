# ADR-0008: Hook Context and Component Lifecycle

## Status

Proposed

## Context

`Mochi.UI.Runtime/Components/Component.cs` currently owns four concerns at once:

1. Hook storage: `_states` list plus `_stateCursor` (slot stability between
   `Build()` calls — this works and must be preserved).
2. State persistence: a `private static readonly StatePersistence _persistence`
   field. `EnableStatePersistence(StatePersistence? persistence = null)`
   accepts an instance but never uses it (DIP violation / real bug).
3. Persistence key: `$"{GetType().Name}.state.{index}"`, which collides between
   components with the same simple name in different namespaces.
4. Animation: `internal async void StartAnimation(...)` with a single
   `IsAnimating` flag shared by all animations on the component; no cancellation,
   and exceptions cannot be observed.

There is also no explicit policy distinguishing **unmount** (temporary removal,
e.g. switching tabs while preserving state) from **destroy** (permanent removal,
release resources and persisted state), nor an extension point for future hooks
(`UseEffect`, `UseMemo`, `UseRef`).

## Decision

Separate hook management from the component primitive:

- Extract a `HookContext` owned by `Component`, holding state slots, the hook
  cursor, and future effect/ref/memo slots. `UseState<T>` delegates to
  `HookContext.GetOrCreate<T>(index, initialValue, invalidate)` — the
  React-style tuple `var (value, setValue) = UseState(...)` is explicitly
  rejected because it captures a value copy instead of a reactive `State<T>`.
- Make persistence **injectable**: replace the `static readonly` field with a
  settable `StatePersistence` assigned by
  `EnableStatePersistence(StatePersistence? persistence = null)` (falling back
  to a new instance). Core owns the persistence contract; the host chooses the
  storage directory.
- Change persistence keys to use `GetType().FullName` plus a stable component
  instance id (when available), avoiding namespace collisions.
- Replace `async void StartAnimation` with a `Task`-returning method accepting a
  `CancellationToken`, coordinated by a runtime animation scheduler instead of
  `Task.Delay(16)` and a shared `IsAnimating` flag.
- Define lifecycle semantics explicitly:
  - **Mount/Unmount** — `ComponentView` detach/reattach preserves component
    instances and their state (navigation keeps tab state).
  - **Destroy** — explicit disposal releases hooks, cancels animations and
    clears persisted state for that instance.
- Add hooks incrementally, in this order, only after stabilization:
  `UseEffect` (post-render side effects + cleanup), `UseRef` (non-invalidating
  references), `UseMemo` (dependency-keyed memoization).

## Consequences

### Positive
- SRP: `Component` coordinates lifecycle; `HookContext` owns hook storage;
  persistence and animations are injectable/schedulable collaborators (DIP).
- OCP: new hooks extend `HookContext` without changing `Component` internals.
- No state key collisions between namespaces; cancellable, observable animations.
- Explicit mount vs destroy semantics support enterprise navigation (e.g. SAF).

### Negative
- Internal refactor of `Component` and migration of `StartAnimation` callers
  (`UseAnimate` hook, `AnimatedWidget`).
- Persisted state keys from 0.1.x change (migration or accepted reset on upgrade).
- Added complexity must stay proportional — no speculative interfaces for
  single-implementation collaborators.

## Alternatives Considered

1. **Keep everything in `Component` and only fix the bugs** — rejected: leaves
   no clean extension point for `UseEffect`/`UseMemo`/`UseRef` and repeats the
   monolithic-class problem.
2. **React-style `UseState` returning `(T, Action<T>)`** — rejected: C# tuples
   capture values, not reactive cells; `State<T>.Value` is already the idiomatic
   Mochi primitive.
3. **Full Clean Architecture layer set around hooks** — rejected: inconsistent
   with ADR-0009 (pragmatic SOLID policy).

## Exit Criteria

Implement `HookContext` + injectable persistence + `FullName` keys +
cancellable animation scheduler, with lifecycle and persistence-collision
tests passing, before starting 0.2 feature work.
