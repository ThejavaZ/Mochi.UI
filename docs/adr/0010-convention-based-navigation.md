# ADR-0010: Convention-Based Navigation and CLI Registration

## Status

Proposed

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
2. The application shell template uses the existing `NavigationController`:

```csharp
MochiApplication.Create()
    .UseTheme(ThemeMode.System)
    .Run<MainWindow>();

// MainWindow
body: Navigation.CurrentPage
```

3. Navigation is available from any component or ViewModel with a single call:
   `Navigation.GoTo<HomePage>()` or `Navigation.GoTo("/home")` and
   `Navigation.GoBack()`.
4. Route discovery is **file-convention based** with an explicit `Routes.cs`
   the developer can edit freely. No hidden Roslyn magic is required for the
   first version; a generator can be added later without changing the API.
5. Tab-style navigation remains supported via `NavigationBar`/`AdaptiveNavigation`
   bound to `Navigation.CurrentPath`.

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
`NavigationController`, and E2E CLI tests cover page creation + navigation
registration.
