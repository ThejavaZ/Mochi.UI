# Philosophy

## Why Mochi Exists

C# is a powerful language, but building UIs has historically been painful.
XAML is verbose, data binding is complex, and hot reload is unreliable.

Mochi changes that by bringing the declarative, reactive programming model
of modern UI frameworks to C#.

## Core Principles

### C# First

No XAML, no markup languages. Everything is written in pure C#.

### Declarative by Design

Describe what you want, not how to draw it:

```csharp
// What you want
Column(Text("Hello"), Button("Click", OnClick));

// Not how to draw it
var column = new StackPanel();
column.Children.Add(new TextBlock { Text = "Hello" });
column.Children.Add(new Button { Content = "Click" });
```

### Reactive by Nature

State changes automatically update the UI:

```csharp
var count = UseState(0);
// When count.Value changes, UI updates automatically
```

### Composition over Configuration

Build complex UIs from simple, reusable parts:

```csharp
Column(
    AppBar("Title"),
    MyCustomComponent(),
    Card(
        Text("Content")));
```

### Developer Experience First

- Fast feedback loops
- Minimal boilerplate
- Intellisense-friendly APIs
- Clear error messages

### Progressive Complexity

- Simple to start: `UseState` + `Component`
- Powerful to grow: MVVM, navigation, theming
- No framework lock-in: use what you need

## Design Goals

1. **Feel modern** — Like Flutter, Compose, or React
2. **Feel native** — C# idioms, .NET conventions
3. **Feel fast** — Minimal rebuilds, efficient rendering
4. **Feel safe** — Strong typing, null safety, testable
5. **Feel fun** — Enjoyable to write and read

## What Mochi Is Not

- Not a replacement for Avalonia (it uses Avalonia as backend)
- Not a game engine
- Not a web framework (though WASM is planned)
- Not a replacement for MVVM (it's optional)

## Inspiration

- **Jetpack Compose** — Declarative UI, state hoisting, composition
- **Flutter** — Widget tree, layout constraints, hot reload
- **React** — Component model, virtual DOM concepts
- **.NET ecosystem** — MVVM, DI, async/await, source generators
