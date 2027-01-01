# ADR-0020: Design System Presets

## Status

Accepted

## Context

Mochi.UI currently resolves colors from `ThemeData` / `ThemeManager` (ADR-0007),
but control chrome is still hardcoded in `AvaloniaRenderer`: button variants,
input borders, navigation pills, alert surfaces, radii and density all follow a
single Fluent-like appearance.

Developers want to choose a complete visual identity for an application —
Fluent/WinUI, Material Design, Cupertino and even nostalgic desktop styles —
with a single line of configuration and without restarting the app. Adding each
style by editing `AvaloniaRenderer` would violate the Open/Closed Principle
and make every new style risky.

Per ADR-0009, abstractions are introduced only when there are multiple real
implementations. A design-system catalog is such a boundary: Mochi will have
several built-in styles plus user-defined corporate styles.

## Decision

Introduce a **declarative Design System** layer in `Mochi.UI.Core/Design/`.

### 1. Separate luminance from identity

- `ThemeMode` (`Light`, `Dark`, `System`) keeps owning luminance (ADR-0007).
- `DesignManager.Current.System` owns the visual identity preset.
- `DesignManager.Current.Resolved` computes
  `System.GetPalette(ThemeManager.Current.Mode)`.
- `ThemeManager.Current.Resolved` delegates to `DesignManager` so existing
  code and `UseTheme(...)` remain compatible.

```csharp
MochiApplication.Create()
    .UseDesignSystem(DesignSystems.Material3)
    .UseTheme(ThemeMode.System)
    .Run<MainWindow>();
```

Runtime switching without restart:

```csharp
DesignManager.Current.System = DesignSystems.Classic95;
```

### 2. Data-driven `DesignSystem` (Open/Closed)

A `DesignSystem` is an immutable descriptor, not a renderer class:

```csharp
public sealed record DesignSystem(
    string Name,
    ThemeData Light,
    ThemeData Dark,
    DesignTokens Tokens);
```

`DesignTokens` groups all non-color decisions:

```text
DesignTokens
├── Shape       → RadiusSm / Md / Lg, ButtonRadius, CardRadius, InputRadius,
│                 BorderThickness
├── Typography  → FontFamily, BaseSize, Scale, LineHeight, LetterSpacing
├── Density     → ControlHeight, SpacingUnit, InputPadding, ButtonPadding
├── Motion      → DurationFast / Normal, Easing
└── Chrome      → SurfaceChrome, ButtonChrome, InputDecoration,
                  NavigationIndicator, Elevation
```

Chrome is expressed with a small set of enumerations so the Avalonia backend
interprets tokens **once**:

| Enum | Values |
|------|--------|
| `SurfaceChrome` | `Flat`, `Elevated`, `Beveled`, `Glass`, `Gradient` |
| `ButtonChrome` | `Filled`, `Tonal`, `Outlined`, `Ghost`, `RaisedBevel`, `Glossy` |
| `InputDecoration` | `Outlined`, `Filled`, `Underline`, `Beveled`, `Terminal` |
| `NavigationIndicator` | `Pill`, `Underline`, `RailBar`, `ClassicTab`, `None` |

Adding a new preset means adding a `DesignSystem` value and registering it;
`AvaloniaRenderer` does not change. A genuinely new chrome effect requires
extending one enum and its interpreter once — a controlled extension point.

### 3. Built-in catalog (all requested styles)

| Preset | Reference | Visual traits |
|--------|-----------|---------------|
| `DesignSystems.Fluent` | WinUI 3 / Fluent 2 | Mica-like surfaces, radius 8, subtle borders, blue accent, compact density |
| `DesignSystems.Material3` | Material You | Tonal surfaces, radius 16–28, filled/tonal buttons, navigation pill |
| `DesignSystems.Cupertino` | iOS / macOS | Translucent surfaces, radius 10–12, system blue, generous spacing |
| `DesignSystems.Classic95` | Windows 95 | `#C0C0C0`, 2px raised/sunken bevels, radius 0, navy titlebar, Tahoma |
| `DesignSystems.ClassicXP` | Windows XP Luna | Rounded blue headers, gradient buttons, olive/green accents |
| `DesignSystems.Aero` | Windows Vista / 7 | Glass highlights, soft gradients, elevated shadows |
| `DesignSystems.RetroMono` | Terminal / DOS | Monospace, sharp edges, phosphor green or amber on black |

`Fluent` is the default to preserve the current look and the team's
WinUI/WPF heritage.

### 4. Registry and custom systems

`DesignSystemRegistry` (exposed as `DesignSystems`):

```csharp
DesignSystems.Register(new DesignSystem("Corporate", light, dark, tokens));
DesignManager.Current.System = DesignSystems.Get("Corporate");
DesignSystems.All   // enumerate for a live gallery
```

Custom systems require no new package and no framework fork.

### 5. Style precedence

```text
WidgetStyle / TextStyle  →  DesignSystem tokens  →  ThemeMode palette  →  backend fallback
```

Explicit per-widget overrides always win. `WidgetStyle` and `TextStyle` keep
their current semantics (ADR-0012, TextStyle work for 0.1.10).

### 6. Runtime refresh contract

`DesignManager.Current.Changed` triggers the host's `ScheduleRebuild()`
(same path as `ThemeManager.Changed`). Cached native controls refresh brushes,
corner radii, paddings and fonts in place; no window recreation.

### 7. CLI and samples

- `mochi new MyApp --design fluent|material3|cupertino|classic95|classicxp|aero|retromono`
- `<MochiDesignSystem>` stored in the generated `.csproj` alongside
  `<MochiArchitecture>` (ADR-0019).
- Generated `Program.cs` includes `.UseDesignSystem(DesignSystems.<Preset>)`.
- `mochi info` reports the active design system.
- `mochi make:theme <name>` generates an editable custom `DesignSystem`.
- `samples/DesignGallery` provides a live switcher for all built-in presets.

## Consequences

### Positive

- One-line application identity, switchable at runtime.
- New presets are data: Open/Closed without interface explosion (ADR-0009).
- Nostalgic styles become a showcase of Mochi's flexibility.
- Removes hardcoded chrome from `AvaloniaRenderer`, improving maintainability.

### Negative

- Advanced effects (true Mica/Acrylic blur, Aero glass, XP gradient titlebars)
  depend on platform capabilities and may be approximated on some OSes.
- Token interpretation adds a small layer to the renderer.
- Seven built-in palettes need visual QA across light and dark modes.

## Alternatives Considered

1. **One renderer class per design system** — rejected: violates OCP and
   duplicates hundreds of lines.
2. **A `IThemeRenderer` interface per control** — rejected by ADR-0009:
   interface explosion for a data-driven problem.
3. **Only Fluent and Material3** — rejected: the catalog should also support
   Cupertino and nostalgic styles requested by users.
4. **XAML-like resource dictionaries** — rejected: no XAML (ADR-0001).

## Exit Criteria

- `DesignSystem`, `DesignTokens`, `DesignManager` and `DesignSystems` catalog
  implemented with all 7 presets.
- `AvaloniaRenderer` reads tokens instead of hardcoded chrome.
- Runtime switching tests cover light/dark and all presets without crashes.
- CLI `--design`, `<MochiDesignSystem>`, `mochi info` and `make:theme` covered
  by E2E tests.
- `samples/DesignGallery` demonstrates live switching.
