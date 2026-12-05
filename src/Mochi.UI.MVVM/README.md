# Mochi.UI.MVVM

MVVM support for Mochi UI applications.

## Components

| Type | Description |
|------|-------------|
| `ObservableObject` | Base class with `INotifyPropertyChanged` |
| `ObservableProperty<T>` | Reactive property with change notification |
| `RelayCommand` | Synchronous command |
| `RelayCommand<T>` | Synchronous command with parameter |
| `AsyncRelayCommand` | Asynchronous command with busy state |
| `AsyncRelayCommand<T>` | Async command with parameter |
| `ViewModel` | Base ViewModel with `IsBusy` and `ErrorMessage` |

## Usage

```csharp
using Mochi.UI.MVVM;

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

    public RelayCommand LoginCommand => new(Login, () => !IsBusy);

    private async void Login()
    {
        await ExecuteAsync(async () =>
        {
            // Authentication logic
            await Task.Delay(1000);
        }, "Login failed");
    }
}
```
