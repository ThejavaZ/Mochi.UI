# Contributing to Mochi.UI

Thank you for your interest in contributing to Mochi.UI!

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Git

### Clone and Build

```bash
git clone https://github.com/ThejavaZ/Mochi.UI.git
cd Mochi.UI
dotnet build Mochi.slnx
```

### Run Tests

```bash
dotnet test Mochi.slnx
```

## Project Structure

```
src/
├── Mochi.UI.Core/              # Core types: Widget, Component, Modifier, Geometry
├── Mochi.UI.Runtime/           # State management, lifecycle, element tree
├── Mochi.UI.Controls/          # UI controls and composition widgets
├── Mochi.UI.Layout/            # Constraint-based layout engine
├── Mochi.UI.Hosting.Avalonia/  # Temporary Avalonia rendering backend
├── Mochi.UI.Navigation/        # Routes, navigation stack, transitions
├── Mochi.UI.MVVM/              # ObservableObject, commands, validation
├── Mochi.UI.MVVM.Generators/   # Source generators (planned)
└── Mochi.CLI/                  # mochi command-line tool

samples/                        # Example applications
tests/                          # xUnit test suite
docs/                           # Documentation
```

## How to Contribute

### Reporting Bugs

1. Check existing issues first.
2. Create a new issue with:
   - Clear description
   - Steps to reproduce
   - Expected vs actual behavior
   - Environment details (.NET version, OS)

### Suggesting Features

1. Check existing issues and roadmap.
2. Create an issue with:
   - Use case description
   - Proposed API (if applicable)
   - Alternatives considered

### Submitting Code

1. Fork the repository.
2. Create a feature branch:

```bash
git checkout -b feature/my-feature
```

3. Make your changes.
4. Add tests for new functionality.
5. Ensure all tests pass:

```bash
dotnet test Mochi.slnx
```

6. Commit with a clear message:

```bash
git commit -m "feat: add my feature"
```

7. Push and create a pull request.

## Code Style

- Use C# naming conventions (PascalCase for public, camelCase for private).
- Use `var` when the type is obvious.
- Add XML doc comments for public APIs.
- Keep methods focused and small.
- Write tests for new functionality.

## Testing

All new features must include tests. Tests live in `tests/Mochi.UI.Tests/`.

```csharp
[Fact]
public void My_feature_works()
{
    // Arrange
    var widget = new MyWidget();

    // Act
    var result = widget.DoSomething();

    // Assert
    Assert.Equal(expected, result);
}
```

## Adding a New Widget

1. Add the widget record in `src/Mochi.UI.Controls/Widgets.cs`:

```csharp
public sealed record MyWidget(string Label) : Widget;
```

2. Add a factory method:

```csharp
public static MyWidget MyWidget(string label) => new(label);
```

3. Add rendering in `src/Mochi.UI.Hosting.Avalonia/AvaloniaRenderer.cs`:

```csharp
MyWidget => new AControls.SomeControl(),
```

4. Add layout measurement in `src/Mochi.UI.Layout/LayoutEngine.cs`:

```csharp
MyWidget => new Size(200, 40),
```

5. Add tests in `tests/Mochi.UI.Tests/`:

```csharp
[Fact]
public void MyWidget_preserves_label()
{
    var widget = MyWidget("Hello");
    Assert.Equal("Hello", widget.Label);
}
```

6. Add a sample demonstrating the widget.

## Documentation

- Update `docs/api-reference.md` for new public APIs.
- Update `docs/architecture.md` for architectural changes.
- Update `README.md` for new features.

## Questions?

Feel free to open an issue for discussion before starting work on
large features.
