<p align="center">
  <img src="assets/branding/logo.webp" alt="Mochi.UI" width="400" />
</p>

<h1 align="center">Mochi.UI</h1>

<p align="center">
  Cross-platform declarative UI framework for .NET.<br/>
  Build beautiful, reactive and modern applications using nothing but C#.
</p>

<p align="center">
  <a href="https://www.nuget.org/profiles/ThejavaZ">
    <img src="https://img.shields.io/nuget/v/Mochi.UI.Core.svg?label=NuGet" alt="NuGet" />
  </a>
  <a href="https://dotnet.microsoft.com/">
    <img src="https://img.shields.io/badge/.NET-10.0-purple" alt=".NET" />
  </a>
  <a href="LICENSE">
    <img src="https://img.shields.io/badge/License-MIT-yellow.svg" alt="License" />
  </a>
  <a href="https://github.com/ThejavaZ/Mochi.UI/actions">
    <img src="https://github.com/ThejavaZ/Mochi.UI/actions/workflows/ci.yml/badge.svg" alt="CI" />
  </a>
</p>

---

## Why Mochi?

Mochi brings the declarative, reactive programming model of Jetpack Compose
and Flutter to C# — without XAML, without boilerplate, without fighting your
framework.

```csharp
public sealed class CounterPage : Component
{
    public override Widget Build()
    {
        var count = UseState(0);

        return Column(
            Modifier.Empty
                .FillMaxSize()
                .Padding(24)
                .Center(),
            Text($"Count: {count.Value}", 28),
            Button("Increment", () => count.Value++));
    }
}
```

## Quick Start

```bash
dotnet tool install --global Mochi.CLI

mochi new MyApp --template counter
cd MyApp
mochi run
```

## Features

- **Declarative UI** — Describe what you want, not how to draw it.
- **Reactive State** — `UseState` automatically updates the UI.
- **Composition** — Build complex UIs from simple widgets.
- **MVVM** — Optional ViewModel, commands, validation, and source generators.
- **Navigation** — Routes, parameters, guards, transitions, deep links.
- **Convention Navigation** — `make:page` registers routes in `Routes.cs`.
- **Layout Engine** — Own constraint-based layout system.
- **Core Widgets** — `Container`, `Grid`, `ListTile`, and icon navigation items.
- **Shared Styling** — `WidgetStyle` with semantic theme roles.
- **Forms** — Typed fields, validation, async submission and wizard state.
- **Hooks and Services** — `UseEffect`, `UseRef`, `UseMemo`, and lightweight services.
- **Theming** — Reactive light, dark and system themes with design tokens.
- **Animations** — Fade, slide, scale with easing functions.
- **Application Shell** — Scaffold, AppBar, FAB, navigation.
- **Accessibility** — Focus management, screen reader support, focus traps.
- **Error Boundaries** — Isolate widget failures.
- **Progressive Architecture** — `simple`, `feature-based` and `clean` project layouts.
- **Assets and Resources** — Images, icons, fonts, themes and `.resx` localization.
- **Services** — API/integration service generators and explicit DI registry.
- **CLI** — `mochi` command-line tool with solution-aware project creation.
- **No XAML** — Everything in pure C#.

## MVVM with Attributes

Like CommunityToolkit.Mvvm, Mochi supports source generators:

```csharp
public partial class LoginViewModel : ViewModel
{
    [ObservableProperty]
    private string _email = "";

    [RelayCommand]
    private async Task LoginAsync()
    {
        await ExecuteAsync(async () =>
        {
            await Task.Delay(1000);
        }, "Login failed");
    }
}
```

See [MVVM Guide](docs/guides/mvvm.md) for manual approach and full details.

## CLI Commands

| Command | Alias | Description |
|---------|-------|-------------|
| `mochi new <name>` | `create` | Create project (`-o`, `-t`, `-a`, `--with`, `--theme`, `--sln`, `--solution`, `--dry-run`) |
| `mochi run` | | Run project |
| `mochi dev` | | Run with hot reload |
| `mochi build` | | Build project |
| `mochi test` | | Run tests |
| `mochi clean` | | Clean bin/obj |
| `mochi add <pkg>` | | Add NuGet dependency |
| `mochi remove <pkg>` | | Remove NuGet dependency |
| `mochi make:page <name>` | `mp` | Generate page (`-o, --output`) |
| `mochi make:component <name>` | `mco` | Generate component (`-o, --output`) |
| `mochi make:viewmodel <name>` | `make:vm`, `mvm` | Generate ViewModel (`-o, --output`) |
| `mochi make:model <name>` | `mm` | Generate plain domain/UI model (`-o, --output`) |
| `mochi make:request <name>` | `mreq` | Generate request DTO and validator |
| `mochi make:enum <name>` | `me` | Generate enum (`--values`, `--flags`) |
| `mochi make:config <name>` | `mcfg` | Generate configuration options |
| `mochi make:service <name>` | `ms` | Generate API/service (`-o, --output`, `--interface`) |
| `mochi make:resource <name>` | `mr`, `make:strings` | Generate `.resx` localization resource (`-o, --output`) |
| `mochi make:all <name>` | | Generate Page + ViewModel + Model |
| `mochi routes` | | List registered navigation routes |
| `mochi assets` | | Validate asset tree and references |
| `mochi info` | | Show project, solution, packages, assets and services |
| `mochi update` | | Align Mochi.UI packages to CLI version (`--dry-run`, `--tool`, `--all`) |
| `mochi analyze` | | Code analysis (`--layout` checks layout hazards) |
| `mochi format` | | Format code |
| `mochi publish` | | Pack Mochi.UI packages (publishing runs in GitHub Actions) |
| `mochi doctor` | | Diagnose environment (incl. mixed package versions) |
| `mochi version` | | Show version |
| `mochi list` | | List available commands |
| `mochi tree` | | Show project file tree |

Generated files never overwrite existing files and return a non-zero exit code when they would.

### Architecture presets

```bash
mochi new MyApp                                   # simple (default)
mochi new SAFCLIENT -t dashboard -a feature-based --sln
mochi new EnterpriseApp -a clean --with mvvm,forms,navigation
```

`make:*` generators adapt to `<MochiArchitecture>` in the `.csproj` and accept
`-f, --feature <name>` for feature-based and clean layouts:

```bash
mochi mp AssetsPage -f Assets
mochi mvm AssetsViewModel -f Assets
mochi ms AssetsService -f Assets
```

## NuGet Packages

| Package | Description |
|---------|-------------|
| [Mochi.UI.Core](https://www.nuget.org/packages/Mochi.UI.Core) | Widgets, geometry, modifiers, themes, accessibility |
| [Mochi.UI.Runtime](https://www.nuget.org/packages/Mochi.UI.Runtime) | State, lifecycle, element tree, error boundaries |
| [Mochi.UI.Controls](https://www.nuget.org/packages/Mochi.UI.Controls) | UI controls organized by category |
| [Mochi.UI.Layout](https://www.nuget.org/packages/Mochi.UI.Layout) | Constraint-based layout engine |
| [Mochi.UI.Navigation](https://www.nuget.org/packages/Mochi.UI.Navigation) | Routes, stack, transitions |
| [Mochi.UI.MVVM](https://www.nuget.org/packages/Mochi.UI.MVVM) | ObservableObject, commands, validation |
| [Mochi.UI.Animation](https://www.nuget.org/packages/Mochi.UI.Animation) | Animations, easing, gestures |
| [Mochi.UI.HotReload](https://www.nuget.org/packages/Mochi.UI.HotReload) | Hot reload server, client and state persistence |
| [Mochi.UI.Hosting.Avalonia](https://www.nuget.org/packages/Mochi.UI.Hosting.Avalonia) | Temporary Avalonia backend |
| [Mochi.CLI](https://www.nuget.org/packages/Mochi.CLI) | Command-line tool |

## Project Structure

```
Mochi.UI/
├── src/
│   ├── Mochi.UI.Core/              # Widget, Geometry, Themes, ThemeManager, StatePersistence, Accessibility
│   ├── Mochi.UI.Runtime/           # Components/, Hooks/, Elements/, State/
│   ├── Mochi.UI.Controls/          # UI widgets organized by category
│   │   ├── Enums/                  # FontWeight, IconKind, ButtonVariant, etc.
│   │   ├── Layout/                 # Column, Row, Box, Stack, Spacer
│   │   ├── Display/                # Text, Icon, Image, Divider, StatCard
│   │   ├── Inputs/                 # Button, TextField, Select, etc.
│   │   ├── Feedback/               # Card, Dialog, Alert, Snackbar, etc.
│   │   ├── Navigation/             # Scaffold, AppBar, FAB, NavigationBar, etc.
│   │   └── Widgets.cs              # Factory methods
│   ├── Mochi.UI.Layout/            # Constraint-based parent-local layout engine
│   ├── Mochi.UI.Navigation/        # Routes, stack, guards, transitions
│   ├── Mochi.UI.MVVM/              # ObservableObject, commands, validation
│   ├── Mochi.UI.MVVM.Generators/   # Source generators
│   ├── Mochi.UI.Animation/         # Animations, easing, gestures
│   ├── Mochi.UI.HotReload/         # Hot reload server, client
│   ├── Mochi.UI.Hosting.Avalonia/  # Rendering/, Layout/, temporary backend
│   └── Mochi.CLI/                  # Commands/, Generators/, Output/, Project/, Templates/
├── samples/                        # 13 example applications
├── tests/                          # xUnit test suite
├── docs/                           # Architecture, guides, API reference
├── assets/branding/                # Logos and brand assets
└── scripts/                        # Publish scripts
```

## Samples

| Sample | Demonstrates |
|--------|-------------|
| [HelloWorld](samples/HelloWorld) | Minimal app |
| [Counter](samples/Counter) | Reactive state |
| [Layout](samples/Layout) | Rows, columns, modifiers |
| [Login](samples/Login) | Text fields, password |
| [LoginMvvm](samples/LoginMvvm) | MVVM with validation |
| [Controls](samples/Controls) | Full control gallery |
| [AdvancedInputs](samples/AdvancedInputs) | Form controls |
| [AppShell](samples/AppShell) | Scaffold, AppBar, FAB |
| [Navigation](samples/Navigation) | Routes, Pokemon API |
| [Reconciliation](samples/Reconciliation) | Dynamic lists |
| [Animations](samples/Animations) | Fade, slide, scale |
| [Dashboard](samples/Dashboard) | Complete dashboard app |
| [LayoutConstraints](samples/LayoutConstraints) | Layout engine |

```bash
dotnet run --project samples/Counter
```

## Architecture

```
Application Layer     Components, ViewModels, Themes
       ↓
Declarative UI        Widgets, Composition, Modifiers
       ↓
State Runtime         UseState, Effects, Lifecycle
       ↓
UI Runtime            Widget Tree → Element Tree → Render Tree
       ↓
Layout Engine         Constraints, Measure, Arrange
       ↓
Rendering             Painter, Text, Images, Shapes
       ↓
Platform              Windowing, Input, DPI, Clipboard
```

## Documentation

- [Getting Started](docs/getting-started/quick-start.md)
- [Architecture](docs/architecture/overview.md)
- [API Reference](docs/api/README.md)
- [Guides](docs/guides/state-management.md)
- [Architecture Decisions](docs/adr/README.md)
- [Contributing](CONTRIBUTING.md)

## Testing

```bash
dotnet test Mochi.slnx
```

**242 tests** covering widgets, typography, form state, runtime hooks and
lifecycle, layout containment, navigation, MVVM, animations, accessibility,
reactive themes, assets and CLI end-to-end flows.

## Roadmap

- [x] Phase 0: Fundamentals
- [x] Phase 1: MVP vertical slice
- [x] Phase 2: Declarative API and layout
- [x] Phase 3: Reactive runtime
- [x] Phase 4: Essential controls
- [x] Phase 5: Layout engine
- [x] Phase 6: Application shell
- [x] Phase 7: Navigation and routing
- [x] Phase 8: MVVM, validation, binding
- [x] Phase 9: Animations and gestures
- [x] Phase 10: Accessibility
- [ ] Phase 11: Advanced hot reload
- [ ] Phase 12: Own renderer (replace Avalonia)
- [ ] Phase 13: Multiplatform (macOS, Android, iOS, Web)

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md).

## License

MIT — see [LICENSE](LICENSE).

## Acknowledgments

- [Avalonia](https://avaloniaui.net/) — Temporary rendering backend
- [Flutter](https://flutter.dev/) — Architectural inspiration
- [Jetpack Compose](https://developer.android.com/jetpack/compose) — API inspiration
- [Laranet](https://github.com/ThejavaZ/Laranet) — HTTP client used in samples

---

<p align="center">
  Built with ❤️ by <a href="https://github.com/ThejavaZ">ThejavaZ</a>
</p>
