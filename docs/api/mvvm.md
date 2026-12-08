# MVVM API

## ObservableObject

Base class with property change notification.

```csharp
public abstract class ObservableObject : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected bool SetProperty<T>(
        ref T field,
        T value,
        [CallerMemberName] string? propertyName = null);

    protected void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null);
}
```

## ViewModel

Extended base with busy state and error handling.

```csharp
public abstract class ViewModel : ObservableObject
{
    public bool IsBusy { get; protected set; }
    public string? ErrorMessage { get; protected set; }
    public ValidationResult ValidationResult { get; }
    public bool IsValid { get; }

    protected virtual Validator? Validator { get; }

    protected void ClearError();
    protected void SetError(string message);
    protected void ClearValidation();
    protected bool Validate();
    protected bool ValidateProperty(string propertyName);
    public string? GetError(string propertyName);

    protected async Task ExecuteAsync(
        Func<Task> operation,
        string? fallbackError = null);
}
```

## RelayCommand

```csharp
public sealed class RelayCommand : ICommand
{
    public RelayCommand(Action execute, Func<bool>? canExecute = null);

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter);
    public void Execute(object? parameter);
    public void RaiseCanExecuteChanged();
}
```

### With Parameter

```csharp
public sealed class RelayCommand<T> : ICommand
{
    public RelayCommand(Action<T?> execute, Func<T?, bool>? canExecute = null);
}
```

## AsyncRelayCommand

```csharp
public sealed class AsyncRelayCommand : ICommand
{
    public AsyncRelayCommand(Func<Task> execute, Func<bool>? canExecute = null);

    public bool IsExecuting { get; }
    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter);
    public void Execute(object? parameter);
    public Task ExecuteAsync();
    public void RaiseCanExecuteChanged();
}
```

Prevents concurrent execution automatically.

## Validator

```csharp
public sealed class Validator
{
    public Validator Rule(string propertyName, Func<object?, string?> validate);
    public Validator Required(string propertyName, string? message = null);
    public Validator Email(string propertyName, string? message = null);
    public Validator MaxLength(string propertyName, int maxLength, string? message = null);
    public Validator When(string propertyName, Func<bool> condition, Func<object?, string?> validate);

    public ValidationResult Validate(object target);
    public ValidationResult ValidateProperty(object target, string propertyName);
}
```

## ValidationResult

```csharp
public sealed class ValidationResult
{
    public static ValidationResult Valid { get; }
    public bool IsValid { get; }
    public IReadOnlyList<ValidationError> Errors { get; }

    public string? GetError(string propertyName);
    public IEnumerable<string> GetErrors(string propertyName);
}
```

## ValidationError

```csharp
public sealed record ValidationError(
    string PropertyName,
    string Message);
```

## Binding

```csharp
public sealed class Binding<T>
{
    public T? Value { get; set; }
    public void Dispose();
}

public sealed class TwoWayBinding<T>
{
    public T? Value { get; set; }
    public void Dispose();
}

public static class MvvmBinding
{
    public static Binding<T> OneWay<T>(
        INotifyPropertyChanged source,
        string propertyName,
        Action? onChanged = null);

    public static TwoWayBinding<T> TwoWay<T>(
        INotifyPropertyChanged source,
        string propertyName,
        Action? onChanged = null);
}
```
