# Mochi.UI.MVVM

MVVM support for Mochi UI applications.

This package provides observable objects, commands, validation, and data binding for the Model-View-ViewModel pattern.

## Installation

```bash
dotnet add package Mochi.UI.MVVM
```

## Quick Start

```csharp
using Mochi.UI.MVVM;

public sealed class LoginViewModel : ViewModel
{
    private string _email = "";
    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    public RelayCommand LoginCommand => new(Login, () => !IsBusy);

    private async void Login()
    {
        await ExecuteAsync(async () =>
        {
            await Task.Delay(1000);
        }, "Login failed");
    }
}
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

`SetProperty` automatically raises `PropertyChanged` only when the value actually changes.

## ViewModel

Extended base with busy state and error handling:

```csharp
public sealed class MyViewModel : ViewModel
{
    public bool IsBusy { get; protected set; }
    public string? ErrorMessage { get; protected set; }

    protected void ClearError() => ErrorMessage = null;
    protected void SetError(string message) => ErrorMessage = message;

    protected async Task ExecuteAsync(
        Func<Task> operation,
        string? fallbackError = null)
    {
        // Sets IsBusy, catches exceptions, clears error
    }
}
```

## Commands

### RelayCommand

Synchronous command:

```csharp
public RelayCommand SaveCommand => new(Save, () => CanSave);
public RelayCommand CancelCommand => new(Cancel);
```

### RelayCommand&lt;T&gt;

Command with parameter:

```csharp
public RelayCommand<string> SelectCommand =>
    new(item => SelectedItem = item);
```

### AsyncRelayCommand

Asynchronous command with busy state:

```csharp
public AsyncRelayCommand SubmitCommand =>
    new(SubmitAsync, () => !IsExecuting);
```

Prevents concurrent execution automatically.

## Validation

### Validator

Fluent validation builder:

```csharp
protected override Validator? Validator { get; } = new Validator()
    .Required(nameof(Email))
    .Email(nameof(Email))
    .Required(nameof(Password))
    .MaxLength(nameof(Password), 50);
```

Available rules:

- `Required()` — Field must not be empty
- `Email()` — Must be valid email format
- `MaxLength()` — Maximum string length
- `When()` — Conditional validation
- `Rule()` — Custom validation

### Using Validation

```csharp
// Validate all properties
protected bool Validate() => base.Validate();

// Validate single property
protected bool ValidateProperty(string propertyName) =>
    base.ValidateProperty(propertyName);

// Get error for a property
public string? GetError(string propertyName) =>
    ValidationResult.GetError(propertyName);

// Check if valid
public bool IsValid => ValidationResult.IsValid;
```

### In ExecuteAsync

```csharp
protected async Task ExecuteAsync(Func<Task> operation)
{
    if (!Validate()) return;  // Auto-validates before execution
    // ... run operation
}
```

## Data Binding

### One-Way Binding

```csharp
var binding = MvvmBinding.OneWay<string>(
    vm,
    nameof(vm.Name),
    onChanged: () => UpdateUI());

binding.Value; // Read current value
binding.Dispose(); // Unsubscribe
```

### Two-Way Binding

```csharp
var binding = MvvmBinding.TwoWay<string>(
    vm,
    nameof(vm.Email),
    onChanged: () => UpdateUI());

binding.Value = "new@email.com"; // Write to ViewModel
binding.Value;                     // Read from ViewModel
```

## Key Types

| Type | Description |
|------|-------------|
| `ObservableObject` | Base with `INotifyPropertyChanged` |
| `ViewModel` | Base with `IsBusy`, `ErrorMessage` |
| `ObservableProperty<T>` | Reactive property |
| `RelayCommand` | Synchronous command |
| `AsyncRelayCommand` | Async command with busy state |
| `Validator` | Fluent validation builder |
| `ValidationResult` | Validation outcome |
| `Binding<T>` | One-way binding |
| `TwoWayBinding<T>` | Two-way binding |

## Dependencies

- `Mochi.UI.Core`
