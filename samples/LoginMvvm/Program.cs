using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.MVVM;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Widgets;

MochiApplication.Create()
    .UseTheme(ThemeData.Dark)
    .UseWindow(options => options.Title = "Mochi Login — MVVM")
    .Run<LoginPage>();

public sealed class LoginViewModel : ViewModel
{
    private string _email = "";
    private string _password = "";
    private bool _isLoggedIn;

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

    public bool IsLoggedIn
    {
        get => _isLoggedIn;
        private set => SetProperty(ref _isLoggedIn, value);
    }

    public bool CanLogin =>
        !IsBusy &&
        !string.IsNullOrWhiteSpace(Email) &&
        !string.IsNullOrWhiteSpace(Password);

    public RelayCommand LoginCommand => new(Login, () => CanLogin);

    public RelayCommand LogoutCommand => new(Logout, () => IsLoggedIn);

    private async void Login()
    {
        await ExecuteAsync(async () =>
        {
            // Simulate authentication
            await Task.Delay(1000);

            if (Email == "admin@test.com" && Password == "password")
            {
                IsLoggedIn = true;
                ClearError();
            }
            else
            {
                SetError("Invalid credentials");
            }
        });
    }

    private void Logout()
    {
        IsLoggedIn = false;
        Email = "";
        Password = "";
        ClearError();
    }
}

public sealed class LoginPage : Component
{
    private readonly LoginViewModel _vm = new();

    public LoginPage()
    {
        _vm.PropertyChanged += (_, _) => RequestRebuild();
    }

    public override Widget Build() =>
        Column(
            Modifier.Empty
                .FillMaxSize()
                .Padding(24)
                .Center(),
            Text(_vm.IsLoggedIn ? "Welcome!" : "Sign in", 28),
            _vm.IsLoggedIn
                ? Column(
                    Text($"Logged in as {_vm.Email}", 16),
                    Button("Logout", () => _vm.LogoutCommand.Execute(null)))
                : Column(
                    TextField(
                        _vm.Email,
                        "Email",
                        value => _vm.Email = value),
                    PasswordField(
                        _vm.Password,
                        "Password",
                        value => _vm.Password = value),
                    Button(
                        _vm.IsBusy ? "Signing in..." : "Sign in",
                        () => _vm.LoginCommand.Execute(null)),
                    _vm.ErrorMessage is not null
                        ? Text(_vm.ErrorMessage, 14)
                        : Text("", 14),
                    Text("Try: admin@test.com / password", 12)));
}
