# ADR-0010: Convention-Based Navigation and CLI Registration

## Status

Accepted

## Context

`Mochi.UI.Navigation` already provides `NavigationController`, `RouteDefinition`,
route parameters, guards, transitions and deep links. However, the generated
`MainWindow` template still uses a manual integer tab (`UseState(0)`) and
`mochi make:page <name>` only writes `Pages/<Name>.cs` — it does not register
the page anywhere. The developer experience goal is "create a page and be able
to navigate to it immediately", comparable to Angular/Laranet conventions,
without opaque magic (ADR-0009).

## Decision

Adopt **convention with explicit override**:

1. `mochi make:page <name>` generates `Pages/<Name>.cs` (with namespace
   `<Project>.Pages`, ADR-0008/0009) **and** registers a route in a generated
   `Routes.cs` (or appends to an existing one) mapping `/<slug>` → `<Name>`.
2. `NavigationService` is a static facade over `NavigationController` that
   maps page `Component` types to routes and wraps them in `ComponentView`
   (so component state survives navigation). The generated `MainWindow` calls
   `AppRoutes.Register()` + `NavigationService.Start("<initial path>")`,
   subscribes to `NavigationService.Changed`, and binds
   `body: NavigationService.BuildCurrent()`.
3. Navigation is available from any component or ViewModel with a single call:
   `NavigationService.GoTo<HomePage>()`, `NavigationService.GoTo("/home")` or
   `NavigationService.GoBack()`.
4. `Routes.cs` contains stable `// ROUTES:START` / `// ROUTES:END` markers so
   `mochi make:page` appends new `NavigationService.Register<Page>("/slug")`
   lines without overwriting developer customisations. The path slug is derived
   from the page class name by stripping an optional `Page` suffix and
   lower-casing the first letter (`CounterPage` → `/counter`, `Home` → `/home`).
   No hidden Roslyn magic is required for the first version; a generator can be
   added later without changing the API.
5. Tab-style navigation remains supported via `NavigationBar`/`AdaptiveNavigation`
   bound to `NavigationService.CurrentPath`.

## Consequences

### Positive
- "Create a page → navigate to it" works out of the box from the CLI.
- Reuses `Mochi.UI.Navigation` instead of duplicating routing logic.
- Explicit `Routes.cs` keeps full developer control (no opaque behaviour).

### Negative
- `Routes.cs` must be kept in sync when files are renamed manually outside the CLI.
- Adds a generated file to the project structure and CLI tests.

## Alternatives Considered

1. **Keep the integer `UseState(0)` tab index** — rejected: does not scale to
   enterprise applications and ignores the existing navigation package.
2. **Pure Roslyn route generator scanning `Pages/`** — deferred: more
   complexity before the CLI convention proves sufficient.

## Exit Criteria

`mochi make:page` registers routes, generated `MainWindow` navigates via
`NavigationService`/`NavigationController`, a generated app builds and runs on
both registered routes, and E2E CLI tests cover page creation + navigation
registration. ✅ Verified 209 tests passing and `mochi new → mp Home → build → run`.
