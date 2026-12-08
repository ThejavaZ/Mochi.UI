# Mochi.UI

> Cross-platform declarative UI framework for .NET. Build beautiful, reactive
> and modern applications using nothing but C#.

[![.NET](https://img.shields.io/badge/.NET-10.0-purple)](https://dotnet.microsoft.com/)
[![NuGet](https://img.shields.io/nuget/v/Mochi.UI.Core.svg)](https://www.nuget.org/profiles/ThejavaZ)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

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

## Features

- **Declarative UI** — Describe what you want, not how to draw it.
- **Reactive State** — `UseState` automatically updates the UI.
- **Composition** — Build complex UIs from simple widgets.
- **MVVM** — Optional ViewModel, commands, and validation.
- **Navigation** — Routes, parameters, guards, transitions, deep links.
- **Layout Engine** — Own constraint-based layout system.
- **Theming** — Light and dark themes with design tokens.
- **Application Shell** — Scaffold, AppBar, FAB, navigation.
- **CLI** — `mochi` command-line tool with 17 commands.
- **No XAML** — Everything in pure C#.

## Quick Start

### Install the CLI

```bash
dotnet tool install --global Mochi.CLI
```

### Create and run a project

```bash
mochi new MyApp --template counter
cd MyApp
mochi run
```

### With hot reload

```bash
mochi dev
```

## CLI Commands

| Command | Description |
|---------|-------------|
| `mochi new <name>` | Create project |
| `mochi create <name>` | Create project (alias) |
| `mochi run` | Run project |
| `mochi dev` | Run with hot reload |
| `mochi build` | Build project |
| `mochi test` | Run tests |
| `mochi clean` | Clean bin/obj |
| `mochi add <pkg>` | Add NuGet dependency |
| `mochi remove <pkg>` | Remove NuGet dependency |
| `mochi make:component <name>` | Generate component |
| `mochi make:page <name>` | Generate page |
| `mochi make:viewmodel <name>` | Generate ViewModel |
| `mochi analyze` | Code analysis |
| `mochi format` | Format code |
| `mochi publish` | Pack for NuGet |
| `mochi doctor` | Diagnose environment |
| `mochi version` | Show version |

## NuGet Packages

| Package | Description |
|---------|-------------|
| [Mochi.UI.Core](https://www.nuget.org/packages/Mochi.UI.Core) | Widgets, geometry, modifiers, themes |
| [Mochi.UI.Runtime](https://www.nuget.org/packages/Mochi.UI.Runtime) | State, lifecycle, element tree |
| [Mochi.UI.Controls](https://www.nuget.org/packages/Mochi.UI.Controls) | UI controls and composition |
| [Mochi.UI.Layout](https://www.nuget.org/packages/Mochi.UI.Layout) | Constraint-based layout engine |
| [Mochi.UI.Navigation](https://www.nuget.org/packages/Mochi.UI.Navigation) | Routes, stack, transitions |
| [Mochi.UI.MVVM](https://www.nuget.org/packages/Mochi.UI.MVVM) | ObservableObject, commands, validation |
| [Mochi.UI.Hosting.Avalonia](https://www.nuget.org/packages/Mochi.UI.Hosting.Avalonia) | Temporary Avalonia backend |
| [Mochi.CLI](https://www.nuget.org/packages/Mochi.CLI) | Command-line tool |

## Project Structure

```
Mochi.UI/
├── src/
│   ├── Mochi.UI.Core/              # Widgets, geometry, constraints, themes
│   ├── Mochi.UI.Runtime/           # State, lifecycle, element tree
│   ├── Mochi.UI.Controls/          # UI controls and composition
│   ├── Mochi.UI.Layout/            # Constraint-based layout engine
│   ├── Mochi.UI.Hosting.Avalonia/  # Temporary Avalonia backend
│   ├── Mochi.UI.Navigation/        # Routes, stack, guards, transitions
│   ├── Mochi.UI.MVVM/              # ObservableObject, commands, validation
│   ├── Mochi.UI.MVVM.Generators/   # Source generators (planned)
│   └── Mochi.CLI/                  # mochi command-line tool
├── samples/
│   ├── HelloWorld/                 # Minimal app
│   ├── Counter/                    # Reactive state
│   ├── Layout/                     # Layout widgets
│   ├── Login/                      # Text fields
│   ├── LoginMvvm/                  # MVVM with validation
│   ├── Controls/                   # Control gallery
│   ├── AdvancedInputs/             # Form controls
│   ├── AppShell/                   # Scaffold, AppBar, FAB
│   ├── Navigation/                 # Routes and Pokemon API
│   ├── Reconciliation/             # Dynamic lists
│   └── LayoutConstraints/          # Layout engine playground
├── tests/
│   └── Mochi.UI.Tests/             # 105 xUnit tests
├── docs/                           # Architecture, API reference, guides
└── scripts/                        # Publish scripts
```

## Samples

| Sample | Demonstrates |
|--------|-------------|
| `HelloWorld` | Minimal app |
| `Counter` | Reactive state with `UseState` |
| `Layout` | Rows, columns, modifiers |
| `Login` | Text fields, password |
| `LoginMvvm` | MVVM, validation, commands |
| `Controls` | Full control gallery |
| `AdvancedInputs` | Select, date, time, calendar |
| `AppShell` | Scaffold, AppBar, FAB, navigation |
| `Navigation` | Routes, parameters, Pokemon API |
| `Reconciliation` | Dynamic lists with keys |
| `LayoutConstraints` | Layout engine calculations |

Run any sample:

```bash
dotnet run --project samples/Counter
```

## Testing

```bash
dotnet test Mochi.slnx
```

## Documentation

- [Getting Started](docs/getting-started.md)
- [Architecture](docs/architecture.md)
- [API Reference](docs/api-reference.md)
- [Contributing](CONTRIBUTING.md)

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
- [ ] Phase 9: Animations and gestures
- [ ] Phase 10: Accessibility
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
