# Development Workflow

How to contribute to Mochi.UI.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Git

## Clone and Build

```bash
git clone https://github.com/ThejavaZ/Mochi.UI.git
cd Mochi.UI
dotnet build Mochi.slnx
```

## Run Tests

```bash
dotnet test Mochi.slnx
```

## Project Structure

```
src/
├── Mochi.UI.Core/              # Widgets, geometry, modifiers, themes
├── Mochi.UI.Runtime/           # State, lifecycle, element tree
├── Mochi.UI.Controls/          # UI controls and composition
├── Mochi.UI.Layout/            # Constraint-based layout engine
├── Mochi.UI.Hosting.Avalonia/  # Temporary Avalonia backend
├── Mochi.UI.Navigation/        # Routes, stack, transitions
├── Mochi.UI.MVVM/              # ObservableObject, commands, validation
├── Mochi.UI.MVVM.Generators/   # Source generators (planned)
└── Mochi.CLI/                  # mochi command-line tool
```

## Making Changes

### 1. Create a Branch

```bash
git checkout -b feature/my-feature
```

### 2. Make Changes

Follow the [Code Standards](standards.md).

### 3. Add Tests

All new features must include tests in `tests/Mochi.UI.Tests/`.

### 4. Run Tests

```bash
dotnet test Mochi.slnx
```

### 5. Commit

```bash
git add .
git commit -m "feat: add my feature"
```

### 6. Push and Create PR

```bash
git push origin feature/my-feature
```

Then create a pull request on GitHub.

## Adding a New Widget

1. Add the widget record in `src/Mochi.UI.Controls/Widgets.cs`
2. Add a factory method in the `Widgets` static class
3. Add rendering in `src/Mochi.UI.Hosting.Avalonia/AvaloniaRenderer.cs`
4. Add layout measurement in `src/Mochi.UI.Layout/LayoutEngine.cs`
5. Add tests in `tests/Mochi.UI.Tests/`
6. Add XML documentation
7. Add a sample if applicable

## Adding a New Command to CLI

1. Add the command in `src/Mochi.CLI/Program.cs`
2. Add documentation in `src/Mochi.CLI/README.md`
3. Test manually with `dotnet run --project src/Mochi.CLI`

## Release Process

1. Update `CHANGELOG.md`
2. Create a tag: `git tag v0.2.0`
3. Push: `git push origin v0.2.0`
4. GitHub Actions publishes to NuGet automatically
