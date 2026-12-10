# Mochi.UI.MVVM

MVVM support for Mochi UI applications.

This package provides observable objects, commands, validation, and data binding
for the Model-View-ViewModel pattern — similar to CommunityToolkit.Mvvm but
built into Mochi.

## Installation

```bash
dotnet add package Mochi.UI.MVVM
```

## Quick Start

### Attribute approach (Source Generator) — recommended

With `[ObservableProperty]` and `[RelayCommand]`, the boilerplate disappears:

```csharp
using Mochi.UI.MVVM;

public partial class LoginViewModel : ViewModel
{
    [ObservableProperty]
    private string _email = "";

    [ObservableProperty]
    private string _password = "";

    [RelayCommand]
    private async Task LoginAsync()
    {
        await ExecuteAsync(async () =>
        {
            await Task.Delay(1000);
        }, "Login failed");
    }
}
```

The source generator automatically creates:

| Generated | From |
|-----------|------|
| `Email` property | `[ObservableProperty] private string _email` |
| `Password` property | `[ObservableProperty] private string _password` |
| `LoginCommand` | `[RelayCommand] private async Task LoginAsync()` |

> **Requirements:** the class must be declared `partial` and inherit from
> `ObservableObject` (or `ViewModel`).
>
> **No setup needed:** the source generator ships inside the `Mochi.UI.MVVM`
> package — it runs as soon as you install it.

### Manual approach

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

## Attributes (Source Generator)

The generator ships inside the `Mochi.UI.MVVM` NuGet package and runs at
compile time. No configuration or extra package is needed.

### [ObservableProperty]

Generates a public property from a private backing field:

```csharp
public partial class MyViewModel : ObservableObject
{
    [ObservableProperty]
    private string _name = "";

    [ObservableProperty]
    private int _count;
}
```

Generates:

```csharp
public string Name
{
    get => _name;
    set
    {
        if (EqualityComparer<string>.Default.Equals(_name, value)) return;
        _name = value;
        OnPropertyChanged(nameof(Name));
    }
}
```

**Naming convention:** `_fieldName` → `FieldName`

**Requirements:**
- Class must be declared `partial`
- Class must inherit `ObservableObject` or `ViewModel` — fields in classes
  outside this hierarchy are ignored
- Raise `PropertyChanged` only when the value actually changes (no-op on same value)

### [RelayCommand]

Generates an `ICommand` from a method:

```csharp
public partial class MyViewModel : ViewModel
{
    [RelayCommand]
    private void Save() { /* ... */ }

    [RelayCommand]
    private async Task LoadAsync() { /* ... */ }

    [RelayCommand]
    private void Select(Item item) { /* ... */ }
}
```

Generates:

```csharp
private RelayCommand? _saveCommand;
public ICommand SaveCommand => _saveCommand ??= new RelayCommand(Save);

private AsyncRelayCommand? _loadCommand;
public ICommand LoadCommand => _loadCommand ??= new AsyncRelayCommand(LoadAsync);

private RelayCommand<Item>? _selectCommand;
public ICommand SelectCommand => _selectCommand ??= new RelayCommand<Item>(Select);
```

**Naming convention:**

| Method | Generated property |
|--------|--------------------|
| `Save()` | `SaveCommand` |
| `LoadAsync()` | `LoadCommand` — the `Async` suffix is stripped (like CommunityToolkit.Mvvm) |
| `Select(Item item)` | `SelectCommand` |

**Generated command type:**

| Method signature | Command |
|------------------|---------|
| `void Save()` | `RelayCommand` |
| `Task LoadAsync()` | `AsyncRelayCommand` (prevents concurrent execution) |
| `void Select(T item)` | `RelayCommand<T>` |
| `Task SendAsync(T item)` | `AsyncRelayCommand<T>` |

### Inspecting the generated code

Add this to your `.csproj` to write the generated files to disk:

```xml
<PropertyGroup>
  <EmitCompilerGeneratedFiles>true</EmitCompilerGeneratedFiles>
  <CompilerGeneratedFilesOutputPath>$(BaseIntermediateOutputPath)generated</CompilerGeneratedFilesOutputPath>
</PropertyGroup>
```

Files appear under `obj/generated/` — useful for debugging and learning.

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

## Comparison: Manual vs Attributes

| Aspect | Manual | Attributes |
|--------|--------|------------|
| Property boilerplate | Write getter/setter | `[ObservableProperty]` |
| Command boilerplate | Create `RelayCommand` | `[RelayCommand]` |
| Requires `partial` | No | Yes |
| Compile-time safety | Yes | Yes |
| Intellisense | Full | Full |
| Debugging | Direct | Can inspect generated code |

**When to use manual:**
- Simple ViewModels with 1-2 properties
- When you need custom property logic
- When you don't want `partial` classes

**When to use attributes:**
- ViewModels with many properties
- Reducing boilerplate
- Following CommunityToolkit patterns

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
| `[ObservableProperty]` | Attribute for source generator |
| `[RelayCommand]` | Attribute for source generator |

## Dependencies

- `Mochi.UI.Core`
