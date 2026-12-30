# ADR-0012: Core Container and View Widget Set

## Status

Proposed

## Context

Comparing Mochi.UI 0.1.8 against real Flutter and WPF application code (counter,
bottom navigation, PokéApi dashboard with `GridView.count` and `ListTile`, WPF
sidebar+`Grid` layout) shows the core widget set covers ~85–90 % of common
scenarios but lacks three frequently used building blocks:

- a general-purpose styled box (`Container` / `Border` in WPF, `Container` in Flutter),
- a multi-column/row layout (`Grid` in WPF, `GridView` in Flutter),
- a standard list row with icon, title, subtitle and tap action (`ListTile`),
- icons per navigation item in `NavigationBar`.

Mochi already provides `Column`, `Row`, `Box`, `Stack`, `Spacer`, `Card`,
`Divider`, `ScrollView`, `ListView`, `Scaffold`, `AppBar`, `FloatingActionButton`,
`NavigationBar`, `NavigationRail`, `AdaptiveNavigation`, `Drawer`, `Dialog`,
`Alert`, `Snackbar`, `BottomSheet`, `Tooltip`, `ProgressBar`, `ProgressRing`,
`StatCard`, `AnimatedContent`, `AnimatedWidget`, `ErrorBoundary`, `ComponentView`,
`If`/`ForEach`/`For`/`When` (Flow), `Anchor`, and `Modifier` with `Expanded()`,
`Flexible()`, `Center()`, `FillMax*`, `Padding`, `Width/Height`.

## Decision

Add **four** core widgets, keeping Mochi's identity (pure C#, modifiers for
flex behaviour, no XAML):

1. **`Container`** — general box with optional `Background` (`UiColor`),
   `Padding`, `BorderColor`, `BorderThickness`, `CornerRadius`, `Width`,
   `Height` and a single child. Unlike `Card`, it has no shadow or forced
   surface colour; `Card` can be expressed as a themed `Container` preset.
2. **`Grid`** — `columns`, `rows`, `spacing` and children with optional
   `columnSpan`/`rowSpan` via modifier/attached property equivalent. Named
   `Grid` (WPF convention), **not** `GridView` (Flutter name).
3. **`ListTile`** — `leading` (`Icon`?), `title`, `subtitle`, `trailing`,
   `onClick`, used by lists, menus and `Drawer`.
4. **`NavigationItem`** — `icon` (`IconKind`), `label`, `onClick`, accepted by
   `NavigationBar` and `AdaptiveNavigation` as an overload alongside the
   existing string-based API.

`Expanded()` and `Center()` stay **modifiers**, not wrapper widgets — simpler
and more idiomatic in C# than Flutter's `Expanded(child: ...)`.

### Shared styling contract

Every `Widget` already accepts the shared **layout contract** through
`Widget.Layout` and the shared **accessibility contract** through
`Widget.Accessibility`. Visual styling is currently inconsistent: `Text`
exposes `TextColor`, `Button` exposes `ButtonVariant`, and surface widgets
style themselves internally. This is sufficient for the MVP but does not yet
allow an application to style any widget consistently.

Add a small optional `WidgetStyle` contract to `Widget` before or alongside
the new core widgets:

```csharp
Text("Welcome")
    .WithStyle(WidgetStyle.Default with
    {
        Foreground = ThemeRole.OnSurface,
        Opacity = 0.8
    });
```

The minimum shared visual properties are `Background`, `Foreground`,
`BorderColor`, `BorderThickness`, `CornerRadius` and `Opacity` (`0..1`).
`Padding`, size, alignment and flex remain in `Modifier`, not `WidgetStyle`.
Font properties and control variants remain widget-specific because they do
not have meaningful semantics for every widget. `Elevation`/shadow also stays
surface-specific until the renderer-independent visual model needs it.

Styles are optional overrides. Renderers resolve them in this order:

1. explicit widget style,
2. widget semantic defaults,
3. current `ThemeManager` theme.

Theme colors should use semantic roles (`Primary`, `Surface`, `OnSurface`,
`MutedText`) rather than hard-coded light/dark RGB values. A style must never
force a light background on a dark theme unless the developer explicitly
requests it. `Container`, `Card`, `ListTile` and navigation items must all
participate in this contract.

Existing APIs such as `Text.WithTextColor` and `Button.WithVariant` remain
compatibility sugar; this does not require a broad breaking rename.

All new widgets must honour ADR-0005 (parent-local bounds, single-pass padding,
Canvas owner), ADR-0006 (visible text wraps and stays contained) and ADR-0009
(add abstractions only when needed).

## Consequences

### Positive
- The Flutter/WPF examples in the project's design notes become expressible
  directly in Mochi.
- `Container` removes the need to misuse `Card` for plain coloured boxes.
- `Grid` + `ListTile` unlock dashboards, settings lists and drawers.
- A shared optional style contract prevents each control from inventing an
  unrelated styling API while preserving widget-specific behaviour.

### Negative
- `Grid` measurement/arrangement adds a new layout case in `LayoutEngine` and
  a native control case in `AvaloniaRenderer` (OCP debt noted in ADR-0009).
- `Card` remains for backwards compatibility rather than being removed.

## Alternatives Considered

1. **Port Flutter's `GridView.count` verbatim** — rejected: WPF-friendly name
   `Grid` is more general (rows + columns + spans).
2. **Add every WPF panel (`DockPanel`, `WrapPanel`, `UniformGrid`, `Canvas`)** —
   deferred: `Anchor` covers most docking needs; `Wrap`/`UniformGrid` can be
   separate packages or later core additions (see ADR-0013).
3. **Put every visual property directly on `Widget`** — rejected: it creates a
   large universal property bag and makes invalid combinations look valid.
4. **Use only widget-specific styling** — rejected: it prevents consistent
   application theming and makes custom controls unnecessarily difficult.

## Exit Criteria

`WidgetStyle` is implemented with semantic theme-role resolution and renderer
tests; `Container`, `Grid`, `ListTile` and `NavigationItem` are implemented
with layout containment tests, renderer tests and samples reproducing the
reference Flutter/WPF layouts before 0.2.
