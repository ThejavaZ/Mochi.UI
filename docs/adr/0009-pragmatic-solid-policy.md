# ADR-0009: Pragmatic SOLID Policy

## Status

Proposed

## Context

Mochi.UI is a young, fast-moving framework. Applying generic SOLID advice
dogmatically can produce twenty single-method interfaces around a CLI or a
widget set, increasing ceremony without reducing coupling. Conversely, ignoring
SOLID entirely leaves concrete couplings in exactly the places where Mochi needs
to evolve: the temporary rendering backend (ADR-0001), reactive state
(ADR-0008), persistent state, theme observation (ADR-0007), and layout
measurement (ADR-0005/0006).

Generic backend examples (repositories, payment providers, employee hierarchies)
do not map one-to-one onto a declarative UI framework; decisions must be grounded
in Mochi's actual module boundaries.

## Decision

Apply SOLID selectively, guided by **concrete module boundaries and real
variability**, not by a rule of "an interface for every class":

| Principle | Where Mochi applies it | How |
|-----------|------------------------|-----|
| **SRP** | Core / Runtime / Layout / Hosting.Avalonia / CLI | Each project has one reason to change; `HookContext` extraction (ADR-0008) separates hook storage from lifecycle |
| **OCP** | Widget set and layout | Widgets extend via new types + their own measurement/rendering cases, minimizing edits to existing orchestration; `ThemeManager` changes colors without changing widgets |
| **LSP** | `Widget`, `ComponentView`, `ThemeData` | Any `Widget` can be substituted in the element/layout tree without breaking reconciliation or containment |
| **ISP** | Core ↔ Host boundary | Small capability contracts: `SystemThemeProvider: Func<bool>`, `StatePersistence` in Core; no Avalonia types in Core |
| **DIP** | Persistence, theme provider, rendering backend | Host injects persistence and OS theme provider; both Core and Avalonia depend on abstractions, honoring ADR-0001 |

**Rule of thumb:** introduce an abstraction only when there are **two or more
implementations** or a **protected architectural boundary** (Core must not
depend on Avalonia). Prefer records, static services and plain classes for
single-implementation code — especially in `Mochi.CLI` commands and project
templates.

Use the standard acronyms `SRP`, `OCP`, `LSP`, `ISP`, `DIP` (plural:
"SOLID principles") in documentation and code comments.

## Consequences

### Positive
- Decoupling is concentrated where Mochi actually changes (backend replacement,
  hooks, theme, persistence).
- Low ceremony in the CLI and templates; faster iteration without interface sprawl.
- Clear review criterion for when to extract an abstraction.

### Negative
- Requires design judgment in reviews; "no interface" can be overused if a
  second implementation appears later.
- Some currently monolithic files (e.g. `CliCommands.cs`) are split for
  readability without introducing architectural abstractions — intentional.

## Alternatives Considered

1. **Full Clean/Hexagonal layers for every CLI command and widget** — rejected:
   high ceremony, no second implementations, slows down DX work.
2. **No explicit policy** — rejected: drift toward either spaghetti coupling or
   interface explosion as contributors join.

## Exit Criteria

Revisit when Mochi adds a second rendering backend (ADR-0001 Phase 12), a plugin
system for widgets/packages, or multiple external persistence providers.
