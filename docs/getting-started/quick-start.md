# Quick Start

Get a Mochi app running in 5 minutes.

## 1. Create a Project

```bash
mochi new MyApp --template counter
cd MyApp
```

## 2. Run It

```bash
mochi run
```

A window opens with a counter. Click "Increment" to see reactive state in action.

## 3. Edit the Code

Open `Program.cs`:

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

Change `Text($"Count: {count.Value}", 28)` to `Text($"Clicks: {count.Value}", 36)`
and save. With `mochi dev`, the UI updates automatically.

## 4. Add More State

```csharp
var count = UseState(0);
var name = UseState("World");

return Column(
    Text($"Hello, {name.Value}!"),
    Text($"Count: {count.Value}"),
    TextField(name.Value, "Your name", v => name.Value = v),
    Button("Increment", () => count.Value++));
```

## 5. Next Steps

- Read the [First Application](first-application.md) guide
- Explore [Layouts](../guides/layouts.md)
- Learn about [State Management](../guides/state-management.md)
