# Getting Started with Mochi.UI

This guide will walk you through creating your first Mochi application.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- A code editor (VS Code, Rider, or Visual Studio)

## Installation

### Option 1: Clone and build from source

```bash
git clone https://github.com/ThejavaZ/Mochi.UI.git
cd Mochi.UI
dotnet build Mochi.slnx
```

### Option 2: Install the CLI

```bash
dotnet tool install --global Mochi.CLI
```

## Create Your First App

### Using the CLI

```bash
mochi create MyApp --template counter
cd MyApp
dotnet run
```

### Manual setup

Create a new console project:

```bash
mkdir MyApp && cd MyApp
dotnet new console -n MyApp
```

Add references to Mochi:

```bash
dotnet add reference ../Mochi.UI/src/Mochi.UI.Core
dotnet add reference ../Mochi.UI/src/Mochi.UI.Runtime
dotnet add reference ../Mochi.UI/src/Mochi.UI.Controls
dotnet add reference ../Mochi.UI/src/Mochi.UI.Hosting.Avalonia
dotnet add package Avalonia.Desktop
```

## Hello World

Replace `Program.cs`:

```csharp
using Mochi.UI.Core;
using Mochi.UI.Controls;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Widgets;

MochiApplication.Create()
    .UseTheme(ThemeData.Dark)
    .Run<HelloPage>();

public sealed class HelloPage : Component
{
    public override Widget Build() =>
        Column(
            Modifier.Empty
                .FillMaxSize()
                .Center(),
            Text("Hello from Mochi!"));
}
```

Run it:

```bash
dotnet run
```

## Reactive Counter

```csharp
using Mochi.UI.Core;
using Mochi.UI.Controls;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Widgets;

MochiApplication.Create()
    .UseTheme(ThemeData.Dark)
    .Run<CounterPage>();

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
            Button("Increment", () => count.Value++),
            Button("Reset", () => count.Value = 0));
    }
}
```

## Key Concepts

### Components

A `Component` is a reusable piece of UI. Override `Build()` to describe what
it looks like:

```csharp
public sealed class MyComponent : Component
{
    public override Widget Build() =>
        Text("Hello!");
}
```

### State

`UseState` creates reactive local state. When the value changes, the UI
automatically updates:

```csharp
var name = UseState("");
// ...
TextField(name.Value, "Name", value => name.Value = value);
```

### Modifiers

Modifiers configure layout, size, and alignment:

```csharp
Column(
    Modifier.Empty
        .FillMaxSize()        // Fill parent
        .Padding(24)          // Add padding
        .Center(),            // Center content
    Text("Hello"));
```

### Widgets

Widgets are the building blocks of your UI:

```csharp
Text("Hello")                           // Text
Button("Click me", OnClick)             // Button
TextField(value, "Placeholder", OnChange) // Input
Column(child1, child2)                  // Vertical stack
Row(child1, child2)                     // Horizontal stack
Card(child1, child2)                    // Surface
```

## Next Steps

- Explore the [samples](../samples/) for more examples
- Read the [Architecture](architecture.md) guide
- Check the [API Reference](api-reference.md)
