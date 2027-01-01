# Frequently Asked Questions

## General

### What is Mochi.UI?

Mochi.UI is a cross-platform declarative UI framework for .NET. It brings the
programming model of Jetpack Compose and Flutter to C# — without XAML, without
boilerplate.

### How is Mochi different from Avalonia?

Mochi is a higher-level framework that currently uses Avalonia as its rendering
backend. Avalonia provides the drawing engine; Mochi provides the declarative
API, reactive state, layout engine, and developer experience.

### Is Mochi production-ready?

Mochi is in active development (v0.1.10). The core is stable for building
applications, but some features like hot reload and the custom renderer are
still in progress.

### Does Mochi require XAML?

No. Everything is written in pure C#.

### What .NET version does Mochi require?

.NET 10.0 or later.

## Installation

### How do I install Mochi?

```bash
dotnet tool install --global Mochi.CLI
mochi new MyApp
```

### Can I use Mochi without the CLI?

Yes. Add NuGet packages directly:

```bash
dotnet add package Mochi.UI.Core
dotnet add package Mochi.UI.Controls
dotnet add package Mochi.UI.Hosting.Avalonia
```

### Why does `mochi create` use NuGet packages instead of project references?

Because Mochi.UI packages are published on NuGet. For local development on the
Mochi source, use `ProjectReference` instead.

## State Management

### Why doesn't my UI update when I change state?

Ensure you're using `UseState` and assigning to `.Value`:

```csharp
// Wrong
var count = 0;
count = 5;  // No UI update

// Correct
var count = UseState(0);
count.Value = 5;  // UI updates
```

### Can I use multiple UseState calls?

Yes, but they must be called in the same order on every build:

```csharp
public override Widget Build()
{
    var name = UseState("");    // Slot 0
    var age = UseState(0);      // Slot 1
    var active = UseState(true); // Slot 2
    // ...
}
```

### Can I use UseState outside Build()?

No. `UseState` must be called within `Build()` to maintain stable slot ordering.

## Layout

### Why isn't my layout responsive?

Ensure you're using `FillMaxSize()` or `FillMaxWidthOfParent()`:

```csharp
// Wrong — natural size only
Column(Text("Hello"));

// Correct — fills parent
Column(
    Modifier.Empty.FillMaxSize(),
    Text("Hello"));
```

### How do I center content?

```csharp
Column(
    Modifier.Empty
        .FillMaxSize()
        .Center(),
    Text("Centered"));
```

### How do I create spacing between elements?

```csharp
Column(
    Text("First"),
    Spacer(16),      // 16px gap
    Text("Second"));
```

## Navigation

### How do I pass data between routes?

```csharp
nav.SetState("/details", userData);
nav.Push("/details");

// In route builder:
var data = nav.GetCurrentState<UserData>();
```

### How do I handle route guards?

```csharp
nav.Register(new RouteDefinition(
    "/admin",
    AdminPage,
    canActivate: _ => isAuthenticated));
```

### How do I persist navigation state?

```csharp
nav.UseStorage(new FileNavigationStackStorage("nav-state.json"));
nav.SaveStack();   // On close
nav.RestoreStack(); // On open
```

## MVVM

### Do I have to use MVVM?

No. MVVM is optional. Use `UseState` for simple components, MVVM for complex logic.

### How do I connect a ViewModel to a Component?

```csharp
public sealed class MyPage : Component
{
    private readonly MyViewModel _vm = new();

    public MyPage()
    {
        _vm.PropertyChanged += (_, _) => RequestRebuild();
    }

    public override Widget Build() =>
        Text(_vm.Name);
}
```

## Theming

### How do I create a custom theme?

```csharp
var theme = new ThemeData
{
    Primary = new UiColor(45, 93, 171),
    Surface = new UiColor(255, 255, 255),
    // ...
};

MochiApplication.Create()
    .UseTheme(theme)
    .Run<App>();
```

### How do I switch themes at runtime?

```csharp
var theme = UseState(ThemeData.Dark);

Button("Toggle", () =>
    theme.Value = theme.Value.IsDark
        ? ThemeData.Default
        : ThemeData.Dark);
```

## CLI

### Why does `mochi dev` fail?

Ensure you're in a directory with a `.csproj` file:

```bash
cd MyApp
mochi dev
```

### How do I update the CLI?

```bash
dotnet tool update --global Mochi.CLI
```

### Can I use `mochi` with a different .NET version?

Mochi requires .NET 10.0. Check with:

```bash
mochi doctor
```

## Contributing

### How do I report a bug?

Use the [bug report template](https://github.com/ThejavaZ/Mochi.UI/issues/new?template=bug_report.yml).

### How do I contribute?

See [CONTRIBUTING.md](../CONTRIBUTING.md).

### Where do I ask questions?

Use the [question template](https://github.com/ThejavaZ/Mochi.UI/issues/new?template=question.yml)
or [GitHub Discussions](https://github.com/ThejavaZ/Mochi.UI/discussions).
