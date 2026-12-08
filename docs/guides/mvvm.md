# MVVM

Mochi supports the Model-View-ViewModel pattern as an optional architecture.

## Overview

MVVM separates your UI from business logic:

```text
View (Component) → binds to → ViewModel → uses → Model
```

## ObservableObject

Base class with property change notification:

```csharp
public sealed class MyViewModel : ObservableObject
{
    private string _name = "";

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }
}
```

`SetProperty` raises `PropertyChanged` only when the value actually changes.

## ViewModel

Extended base with busy state and error handling:

```csharp
public sealed class LoginViewModel : ViewModel
{
    private string _email = "";
    private string _password = "";

    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    // IsBusy and ErrorMessage are built-in
}
```

## Commands

### RelayCommand

```csharp
public sealed class MyViewModel : ViewModel
{
    public RelayCommand SaveCommand => new(Save, () => CanSave);

    private void Save()
    {
        // Save logic
    }
}
```

### AsyncRelayCommand

```csharp
public sealed class MyViewModel : ViewModel
{
    public AsyncRelayCommand SubmitCommand =>
        new(SubmitAsync, () => !IsExecuting);

    private async Task SubmitAsync()
    {
        await Task.Delay(1000);
    }
}
```

Prevents concurrent execution automatically.

### RelayCommand with Parameter

```csharp
public RelayCommand<string> SelectCommand =>
    new(item => SelectedItem = item);
```

## Validation

### Define Rules

```csharp
public sealed class LoginViewModel : ViewModel
{
    protected override Validator? Validator { get; } = new Validator()
        .Required(nameof(Email))
        .Email(nameof(Email))
        .Required(nameof(Password))
        .MaxLength(nameof(Password), 50);
}
```

### Available Rules

```csharp
.Required("Name")                    // Must not be empty
.Email("Email")                      // Must be valid email
.MaxLength("Password", 50)           // Max 50 characters
.When("Age", () => IsAdult, ...)     // Conditional
.Rule("Custom", value => ...)        // Custom validation
```

### Validate on Change

```csharp
public string Email
{
    get => _email;
    set
    {
        if (SetProperty(ref _email, value))
            ValidateProperty(nameof(Email));
    }
}
```

### Get Errors

```csharp
public string? GetError(string propertyName) =>
    ValidationResult.GetError(propertyName);
```

### Auto-validate in ExecuteAsync

```csharp
protected async Task ExecuteAsync(Func<Task> operation)
{
    if (!Validate()) return;  // Auto-validates
    // ... run operation
}
```

## Binding

### One-Way Binding

```csharp
var binding = MvvmBinding.OneWay<string>(
    vm,
    nameof(vm.Name),
    onChanged: () => UpdateUI());

binding.Value;     // Read
binding.Dispose(); // Cleanup
```

### Two-Way Binding

```csharp
var binding = MvvmBinding.TwoWay<string>(
    vm,
    nameof(vm.Email),
    onChanged: () => UpdateUI());

binding.Value = "new@email.com"; // Write
binding.Value;                     // Read
```

## Complete Example

### ViewModel

```csharp
public sealed class LoginViewModel : ViewModel
{
    private string _email = "";
    private string _password = "";
    private bool _isLoggedIn;

    public string Email
    {
        get => _email;
        set
        {
            if (SetProperty(ref _email, value))
                ValidateProperty(nameof(Email));
        }
    }

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public bool IsLoggedIn
    {
        get => _isLoggedIn;
        private set => SetProperty(ref _isLoggedIn, value);
    }

    protected override Validator? Validator { get; } = new Validator()
        .Required(nameof(Email))
        .Email(nameof(Email))
        .Required(nameof(Password));

    public bool CanLogin => !IsBusy && !string.IsNullOrWhiteSpace(Email);

    public RelayCommand LoginCommand => new(Login, () => CanLogin);

    private async void Login()
    {
        await ExecuteAsync(async () =>
        {
            await Task.Delay(1000);
            if (Email == "admin@test.com" && Password == "password")
                IsLoggedIn = true;
            else
                SetError("Invalid credentials");
        });
    }
}
```

### View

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
            Modifier.Empty.FillMaxSize().Padding(24).Center(),
            Text("Sign in", 28),
            TextField(_vm.Email, "Email", v => _vm.Email = v),
            _vm.GetError(nameof(_vm.Email)) is { } err
                ? Text(err, 12)
                : Text("", 12),
            PasswordField(_vm.Password, "Password", v => _vm.Password = v),
            Button(
                _vm.IsBusy ? "Signing in..." : "Sign in",
                () => _vm.LoginCommand.Execute(null)),
            _vm.ErrorMessage is not null
                ? Text(_vm.ErrorMessage, 14)
                : Text("", 14));
}
```

## When to Use MVVM

| Use Case | Recommended |
|----------|-------------|
| Simple counter | `UseState` |
| Form with validation | MVVM |
| Complex business logic | MVVM |
| Data fetching | MVVM |
| Reusable components | `UseState` |
| App-wide state | MVVM |

You can combine both: components with `UseState` that reference ViewModels.
