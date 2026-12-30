# ADR-0007: Reactive Theme Management

## Status

Accepted

## Context

`ThemeData` was passed once to `MochiApplicationBuilder.UseTheme(ThemeData)` and
stored in `AvaloniaRenderer`. Changing a theme at runtime was impossible: the
Settings page's "Dark mode" switch only mutated local `UseState` and nothing in
the visual tree changed. `ThemeData.System` was deferred because OS detection
requires a platform backend, and Core must not reference Avalonia (ADR-0001).

## Decision

Introduce `ThemeManager` in `Mochi.UI.Core` as the reactive theme authority:

- `ThemeMode { Light, Dark, System }` and `ThemeManager.Current` (one per app).
- `Resolved` returns the current `ThemeData`; `IsDark` reflects the resolved
  theme; `Changed` is raised only when `IsDark` actually changes.
- `SystemThemeProvider: Func<bool>` is supplied by the host (Interface
  Segregation / Dependency Inversion): Core stays Avalonia-free. On Avalonia,
  `MochiApplication` provides `() => ActualThemeVariant == ThemeVariant.Dark`
  and subscribes to `ActualThemeVariantChanged` → `RefreshSystemPreference()`.
- `MochiApplicationBuilder.UseTheme(ThemeMode)` (and the existing
  `UseTheme(ThemeData)` overload) configure `ThemeManager.Current`.
- `MochiApplication` subscribes **once** to `ThemeManager.Changed` and calls
  `ScheduleRebuild()`, updates `RequestedThemeVariant` (`ThemeVariant.Default`
  in System mode) and `_window.Background`.
- `AvaloniaRenderer` resolves `_theme => ThemeManager.Current.Resolved` on
  every render pass; `UpdateCore` refreshes native colors that change with the
  theme (e.g. `Card.Border.Background`/`BorderBrush`, `Divider`, `AppBar`).
- `Switch` renders as `Avalonia.Controls.ToggleSwitch` with a visible track and
  thumb instead of an unstyled `ToggleButton` gray rectangle.

Public one-line API:

```csharp
MochiApplication.Create().UseTheme(ThemeMode.System).Run<MainWindow>();

// From any page or ViewModel — no per-page subscriptions:
ThemeManager.Current.Mode = isDark ? ThemeMode.Dark : ThemeMode.Light;
```

## Consequences

### Positive
- Runtime light/dark switching re-renders the entire tree (AppBar, Cards,
  Buttons, Navigation) without restarting the app.
- System mode follows OS preference changes live.
- Pages and ViewModels need no manual subscriptions to the host.
- Core remains free of Avalonia references, honoring ADR-0001.

### Negative
- `ThemeManager.Current` is a process-wide singleton; multi-window apps with
  independent themes would need per-window manager injection.
- Tests that mutate `ThemeManager.Current` must reset it to avoid cross-test state.

## Alternatives Considered

1. **Add `ThemeData.System` as a static value** — rejected: a static value cannot
   observe OS changes; it only delegates the problem to the caller.
2. **Per-page subscriptions to a theme event** — rejected: poor DX and easy to
   leak handlers.
3. **Inject a full `IHostThemeService` interface into Core** — rejected: broader
   coupling than a single `Func<bool>` capability provider (ISP).

## Exit Criteria

Revisit when supporting multiple top-level windows with different themes, or
when replacing the Avalonia backend requires a different OS theme observation API.
