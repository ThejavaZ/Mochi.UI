using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Widgets;

MochiApplication.Create()
    .UseTheme(ThemeData.Default)
    .Run<LoginPage>();

public sealed class LoginPage : Component
{
    public override Widget Build()
    {
        var email = UseState("");
        var password = UseState("");
        var message = UseState("Enter your credentials");

        return Column(
            Modifier.Empty
                .FillMaxSize()
                .Padding(24)
                .Center(),
            Text("Sign in"),
            Text("Email", 14),
            TextField(email.Value, "Email", value => email.Value = value),
            Text("Password", 14),
            TextField(password.Value, "Password", value => password.Value = value, isPassword: true),
            Button("Sign in", () =>
                message.Value = string.IsNullOrWhiteSpace(email.Value)
                    ? "Email is required"
                    : "Login submitted"),
            Text(message.Value, 16));
    }
}
