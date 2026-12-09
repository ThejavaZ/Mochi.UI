# ADR-0003: Widget/Element/RenderObject Architecture

## Status

Accepted

## Context

The framework needs to efficiently update the UI when state changes. Options:

1. **Immediate mode** (Dear ImGui style) — Redraw everything every frame
2. **Retained mode with diffing** (React style) — Keep tree, diff, patch
3. **Retained mode with dirty tracking** (Flutter style) — Mark dirty, update only what changed

## Decision

Use Flutter's three-tree architecture:

- **Widget Tree** — Immutable descriptions, regenerated on every build
- **Element Tree** — Persistent instances, maintain identity across rebuilds
- **Render Tree** — Platform-specific controls, updated by renderer

```text
Build() → Widget Tree → Reconcile → Element Tree → Render → Screen
```

## Consequences

### Positive

- Only changed elements update their native controls
- Keyed reconciliation preserves identity across list reordering
- Stateless widgets are cheap to create
- Clear separation between description and rendering

### Negative

- More complex than immediate mode
- Requires careful reconciliation logic
- Memory overhead from persistent element tree
- Debugging is harder (three trees to inspect)

## Alternatives Considered

1. **Immediate mode** — Simpler but wasteful, no state persistence
2. **Virtual DOM diffing** (React) — Similar but requires GC-heavy allocation
3. **Direct binding** (WPF) — Tight coupling between UI and data

## Exit Criteria

When performance profiling shows reconciliation is a bottleneck, consider
moving to a more granular dirty-marking system.
