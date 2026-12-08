# Design Principles

The principles that guide Mochi's architecture.

## 1. Separation of Concerns

Each package has a single responsibility:

```text
Mochi.UI.Core        → Types and contracts
Mochi.UI.Runtime     → Behavior and lifecycle
Mochi.UI.Controls    → Widget definitions
Mochi.UI.Layout      → Layout calculations
Mochi.UI.Hosting.*   → Platform integration
```

## 2. Dependency Inversion

Dependencies flow toward the core, never away:

```text
Good:  Controls → Core
Bad:   Core → Controls
```

## 3. Immutability

Widgets are immutable. Changes create new instances:

```csharp
var text = Text("Hello");
var modified = text.WithFontSize(28);  // text unchanged
```

## 4. Composition over Inheritance

Build complex UIs from simple parts:

```csharp
// Composition
Column(
    AppBar("Title"),
    MyContent(),
    NavigationBar(...));

// Not inheritance
class MyPage : AppBarPage { /* ... */ }
```

## 5. Progressive Complexity

Start simple, grow as needed:

```text
Level 1: UseState + Component
Level 2: Modifiers + Layout
Level 3: Navigation
Level 4: MVVM
Level 5: Theming + Animation
```

## 6. Developer Experience

- Fast feedback loops
- Minimal boilerplate
- Clear error messages
- Intellisense-friendly APIs

## 7. Testability

- Pure functions where possible
- Injectable dependencies
- No hidden state
- Deterministic behavior

## 8. Performance

- Batch updates via scheduler
- Selective reconciliation
- Persistent element tree
- Minimal allocations

## 9. Accessibility

- Semantic widgets
- Keyboard navigation
- Screen reader support (planned)

## 10. Platform Independence

- Core has zero platform dependencies
- Platform-specific code isolated in hosting packages
- Layout engine is platform-agnostic
