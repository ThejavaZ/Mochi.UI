# State Management

Mochi provides built-in reactive state management. No external state library needed.

## UseState

`UseState` creates local reactive state within a component. When the value changes,
the UI automatically updates.

```csharp
public sealed class CounterPage : Component
{
    public override Widget Build()
    {
        var count = UseState(0);

        return Column(
            Text($"Count: {count.Value}"),
            Button("Increment", () => count.Value++));
    }
}
```

### How it works

1. `UseState(0)` creates a state slot on the first build
2. On subsequent builds, the same slot is returned (stable order)
3. Setting `count.Value` triggers invalidation
4. The scheduler batches updates into a single rebuild per frame

### Multiple state variables

```csharp
public sealed class FormPage : Component
{
    public override Widget Build()
    {
        var email = UseState("");
        var password = UseState("");
        var isValid = UseState(false);

        return Column(
            TextField(email.Value, "Email", v => email.Value = v),
            TextField(password.Value, "Password", v => password.Value = v),
            Button("Submit", () => isValid.Value =
                !string.IsNullOrWhiteSpace(email.Value) &&
                !string.IsNullOrWhiteSpace(password.Value)));
    }
}
```

## State Types

## Effects, References and Memoization

```csharp
var renderCount = UseRef(0);
var total = UseMemo(() => items.Count * price, items.Count, price);

UseEffect(() =>
{
    renderCount.Value++;
    return () => Console.WriteLine("Cleaning up");
}, route);
```

Effects run after a build, rerun when dependencies change and clean up before
the next run or when the component is destroyed.

Application services can be registered explicitly:

```csharp
Component.Services
    .AddSingleton(new ApiClient());

var api = UseService<ApiClient>();
```

### Primitive state

```csharp
var count = UseState(0);           // int
var name = UseState("");           // string
var isActive = UseState(false);    // bool
```

### Collection state

```csharp
var items = UseState(new List<string>());
items.Value.Add("New item");
items.Value = items.Value.ToList(); // Trigger update
```

### Object state

```csharp
var user = UseState(new User());
user.Value.Name = "Javier";
user.Value = user.Value with { Name = "Javier" }; // Trigger update
```

## State Updates

### Direct assignment

```csharp
count.Value = 42;
```

### Functional update

```csharp
count.Value++;
count.Value += 10;
count.Value = count.Value * 2;
```

### Conditional update

```csharp
if (condition)
{
    count.Value = 100;
}
```

## Best Practices

### Keep state close to where it's used

```csharp
// Good: state lives in the component that uses it
public sealed class TogglePage : Component
{
    public override Widget Build()
    {
        var isOn = UseState(false);
        return Switch(isOn.Value, "Toggle", v => isOn.Value = v);
    }
}
```

### Don't duplicate state

```csharp
// Bad: duplicating state
var count = UseState(0);
var doubleCount = UseState(0); // Derived, not independent

// Good: compute derived values
var count = UseState(0);
var display = $"Count: {count.Value}"; // Computed during build
```

### Reset state when needed

```csharp
// Reset form
email.Value = "";
password.Value = "";
isValid.Value = false;
```

## State with MVVM

For complex applications, combine `UseState` with ViewModels:

```csharp
public sealed class LoginPage : Component
{
    private readonly LoginViewModel _vm = new();

    public LoginPage()
    {
        _vm.PropertyChanged += (_, _) => RequestRebuild();
    }

    public override Widget Build() =>
        Column(
            TextField(_vm.Email, "Email", v => _vm.Email = v),
            Button("Login", _vm.LoginCommand.Execute));
}
```

See [MVVM guide](mvvm.md) for details.
