# First Application

Build a complete Mochi application from scratch.

## Project Structure

```
MyApp/
├── MyApp.csproj
├── Program.cs
├── Pages/
│   └── HomePage.cs
├── Components/
│   └── UserCard.cs
└── ViewModels/
    └── HomeViewModel.cs
```

## Entry Point

`Program.cs` is the application entry point:

```csharp
using Mochi.UI.Core;
using Mochi.UI.Hosting.Avalonia;
using static Mochi.UI.Controls.Widgets;

MochiApplication.Create()
    .UseTheme(ThemeData.Dark)
    .UseWindow(options =>
    {
        options.Title = "My App";
        options.Width = 900;
        options.Height = 600;
    })
    .Run<HomePage>();
```

## Create a Page

```csharp
// Pages/HomePage.cs
using Mochi.UI.Core;
using Mochi.UI.Controls;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Widgets;

public sealed class HomePage : Component
{
    public override Widget Build()
    {
        var name = UseState("World");

        return Column(
            Modifier.Empty
                .FillMaxSize()
                .Padding(24)
                .Center(),
            Text($"Hello, {name.Value}!", 32),
            TextField(name.Value, "Enter your name", v => name.Value = v));
    }
}
```

## Create a Component

```csharp
// Components/UserCard.cs
using Mochi.UI.Core;
using Mochi.UI.Controls;
using static Mochi.UI.Controls.Widgets;

public sealed class UserCard : Component
{
    public override Widget Build() =>
        Card(
            Text("User Card", 18),
            Divider(),
            Text("Click to view profile", 14));
}
```

## Use Components

```csharp
// In HomePage.cs
public override Widget Build() =>
    Column(
        UserCard(),
        UserCard(),
        UserCard());
```

## Add State

```csharp
public sealed class CounterPage : Component
{
    public override Widget Build()
    {
        var count = UseState(0);

        return Column(
            Text($"Count: {count.Value}"),
            Button("Increment", () => count.Value++),
            Button("Reset", () => count.Value = 0));
    }
}
```

## Run It

```bash
mochi run
```

Or with hot reload:

```bash
mochi dev
```
