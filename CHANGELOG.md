# Changelog

All notable changes to Mochi.UI will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added
- Source generator infrastructure for `[ObservableProperty]` and `[RelayCommand]`
- GitHub Actions CI/CD workflows
- Issue templates and PR template
- NuGet packaging infrastructure
- Comprehensive documentation (Getting Started, Architecture, API Reference)
- Security policy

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
