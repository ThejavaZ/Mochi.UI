# Changelog

All notable changes to Mochi.UI will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [0.1.11] - 2027-01-01

### Added
- Seven design-system presets: Fluent, Material3, Cupertino, Classic95,
  ClassicXP, Aero and RetroMono.
- Live `DesignManager` switching and the `DesignGallery` sample.
- `CultureManager`, `UseCulture(...)` and generated `.resx` resource accessors.
- `MochiApplication` host controls: `Current`, `Reload`, `Exit`, `Restart`,
  `Minimize`, `Restore` and `Activate`.
- Progressive `simple`, `feature-based` and `clean` architecture generation.
- `RelayCommand` support for non-void synchronous methods.

### Fixed
- Reliable root invalidation after hot-reload rebuilds.
- AppBar action ownership during rebuilds.
- ScrollView/ListView child layout and rendering.
- Adaptive navigation rail sizing.
- Alert and tooltip theme contrast.
- TextField and PasswordField state preservation across resize/rebuild.
- Password reveal control integrated into the input surface.
- Built-in icons replaced with centered vector geometries.
- RelayCommand generator no longer silently ignores methods returning `bool`
  or another synchronous value.

### Quality
- Added DesignGallery, localization, widget stability and MVVM generator
  regression coverage.
- Full suite: 244 tests passing.

## [0.1.10] - 2026-12-31

### Added
- `TextStyle` for reusable typography, internal alignment, transforms, letter
  spacing, line height, font families, decorations and selectable text.
- Application `Assets/` convention with `AssetResolver`, font registration and
  asset copying to output (ADR-0016).
- CLI commands `make:service` (`ms`), `make:resource` (`mr`, `make:strings`),
  `assets`, `info`, `update`, `make:request` (`mreq`), `make:enum` (`me`),
  `make:config` (`mcfg`) and `routes` (ADR-0017, ADR-0018).
- `mochi new`/`create` support `-o, --output`, `-a, --architecture`, `--with`
  and `--dry-run`; all `make:*` generators support `-o, --output`,
  `-p, --project`, `-f, --feature` and `--dry-run` (ADR-0018, ADR-0019).
- Progressive architecture presets (`simple`, `feature-based`, `clean`) with
  architecture-aware generation, `<MochiArchitecture>` metadata and
  feature-based `Routes.cs` namespaces (ADR-0019).

### Fixed
- Cached text, buttons and text fields now refresh their colors when the
  runtime theme changes in either direction.
- Default text no longer remains white after switching from dark to light mode.
- AppBar leading and action widgets now render safely during rebuilds.
- ScrollView/ListView children now receive layout and render inside their
  scrollable canvas.
- Adaptive navigation rails size themselves for their longest label.
- Alert and tooltip surfaces now use theme-aware foreground/background colors.
- Grid children receive finite widths even when the parent is unbounded.
- Labeled switches, checkboxes and radio buttons reserve enough intrinsic width.
- `TextField` now renders persistent labels, helper/error text and focus borders.
- `PasswordField` reveal icon is integrated into the input border and preserves
  typed text across rebuilds.
- All built-in icons now use centered 24x24 vector geometries instead of font
  glyphs, including AppBar actions and navigation items.
- Reactive `.resx` localization through `CultureManager`, `UseCulture(...)` and
  generated resource accessors.

### Documentation and Quality
- Accepted ADRs 0016, 0017, 0018 and 0019.
- Updated READMEs, forms guide, state management guide, navigation guide,
  installation and release docs.
- Full suite: 242 tests passing.

## [0.1.9] - 2026-12-29

### Added

#### Navigation and Application Structure

- Convention-based `Routes.cs` generation for `mochi make:page`.
- `NavigationService` facade with generic page registration, `GoTo<T>()`,
  `GoBack()` and `BuildCurrent()`.
- `Container`, `Grid`, `ListTile` and `NavigationItem` widgets.
- Icon-aware navigation destinations for `NavigationBar`, `NavigationRail` and
  `AdaptiveNavigation`.
- Shared `WidgetStyle` with semantic `ThemeRole` resolution.

#### Runtime Hooks and Services

- `UseEffect` with dependency tracking and cleanup.
- Stable `UseRef<T>` references.
- Dependency-aware `UseMemo<T>` values.
- Lightweight singleton/transient `ServiceRegistry`.
- `Component.UseService<T>()`.

#### Forms

- Typed `FormController` and `FormField<T>`.
- Dirty/touched field state and synchronous validation.
- Asynchronous validation with cancellation.
- `SubmitAsync` and `FormWizardController`.
- `Form` composition widget.
- Common `TextField` presentation properties: labels, helper text, errors,
  required state, input kind, max length, read-only and enabled state.

#### CLI

- `mochi new <name> --sln`.
- `mochi new <name> --solution <path>`.
- Automatic `.slnx` project registration through `dotnet sln`.
- Clear English diagnostics and non-zero exit codes for invalid options.

### Changed

- Generated applications use `NavigationService` and generated `Routes.cs`
  instead of manual tab-only navigation.
- Bottom navigation uses theme-aware Material-style active pills.
- Runtime theme changes refresh cached navigation, app bar and surface colors.
- Row layout shrinks visible wrapping text to keep controls inside parent
  content boxes.
- Generated project documentation now includes Pages, Components, ViewModels
  and Models.

### Fixed

- Long visible text no longer escapes cards or parent content boxes.
- Switches and trailing controls remain contained and aligned inside cards.
- Bottom navigation no longer stays white in dark mode.
- Centered and right-aligned text now respects its horizontal alignment.
- Generated projects start on the same route that `Routes.cs` registers.

### Documentation and Quality

- Accepted ADRs 0010, 0011, 0012, 0014 and 0015.
- Added navigation, hooks, services, forms and CLI solution documentation.
- Added regression coverage for layout containment, theme switching, forms,
  navigation, hooks, services and CLI solution workflows.
- Full suite: 225 tests passing.

## [0.1.0] - 2026-12-05

### Added

#### Core
- `Widget`, `Component`, `Element` base types
- `Modifier` system (padding, alignment, sizing, flex)
- `UseState<T>` reactive local state
- `State<T>` container with change notification
- `UpdateScheduler` for batching UI updates
- `ElementTree` with reconciliation (positional and keyed)
- `ThemeData` with light and dark themes
- Geometry types: `Size`, `Offset`, `Rect`, `Constraints`

#### Layout Engine
- `LayoutEngine` with constraint-based layout
- `Column`, `Row`, `Box`, `Stack` layout widgets
- `Expanded` and `Flexible` for space distribution
- `MainAxisAlignment` and `CrossAxisAlignment`
- Width/height modifiers with min/max constraints
- `Spacer` widget

#### Controls
- `Text`, `Button`, `IconButton`, `Icon`
- `TextField`, `PasswordField` with reveal button
- `Checkbox`, `Switch`, `RadioButton`, `Slider`
- `Select`, `DatePicker`, `TimePicker`, `Calendar`
- `ProgressBar`, `ProgressRing`
- `Image`, `Card`, `Divider`
- `ScrollView`, `ListView`

#### Application Shell
- `Scaffold` with AppBar, FAB, BottomBar, Drawer, Dialog, Snackbar, BottomSheet slots
- `AppBar` with title
- `FloatingActionButton`
- `NavigationBar`, `NavigationRail`, `AdaptiveNavigation`
- `Drawer` with backdrop and close behavior
- `Dialog` modal with backdrop
- `Snackbar` overlay
- `BottomSheet` overlay
- `Tooltip` with native hover
- Window configuration (`WindowOptions`)

#### Navigation
- `NavigationController` with routes, push/pop/replace
- Route parameters (`{id}`)
- Query parameters (`?key=value`)
- Nested routes with `Group`
- Route guards (`CanActivate`)
- Transitions: None, Fade, Slide, Scale
- `BeforeNavigate` event with async cancellation
- `NavigationCompleted` event
- Stack persistence (`SaveStack`/`RestoreStack`)
- Deep links (`ResolveDeepLink`)
- Navigation state passing between routes
- Full history inspection

#### MVVM
- `ObservableObject` with `INotifyPropertyChanged`
- `ObservableProperty<T>` reactive properties
- `RelayCommand` and `RelayCommand<T>`
- `AsyncRelayCommand` with busy state
- `ViewModel` base with `IsBusy`, `ErrorMessage`
- `Validator` with fluent API (Required, Email, MaxLength)
- `ValidationResult` and `ValidationError`
- `Binding<T>` and `TwoWayBinding<T>`
- `MvvmBinding` factory methods

#### CLI
- `mochi version` — Show version
- `mochi doctor` — Diagnose environment
- `mochi create` — Create project from templates (minimal, counter, dashboard)
- `mochi run` — Run project
- `mochi dev` — Run with hot reload
- `mochi build` — Build project
- `mochi test` — Run tests

#### Theming
- `ThemeData.Default` and `ThemeData.Dark`
- Design tokens: Primary, Surface, Background, Text, Border, Error, Success
- Fluent theme integration in Avalonia backend

#### Samples
- HelloWorld
- Counter
- Layout
- Login
- LoginMvvm (with validation)
- Controls
- AdvancedInputs
- AppShell
- Navigation (with Pokemon API)
- Reconciliation
- LayoutConstraints

#### Testing
- 92 xUnit tests covering core, runtime, controls, layout, navigation, MVVM

[Unreleased]: https://github.com/ThejavaZ/Mochi.UI/compare/v0.1.0...HEAD
[0.1.0]: https://github.com/ThejavaZ/Mochi.UI/releases/tag/v0.1.0
