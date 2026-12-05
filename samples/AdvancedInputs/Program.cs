using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Widgets;

MochiApplication.Create()
    .UseTheme(ThemeData.Dark)
    .Run<AdvancedInputsPage>();

public sealed class AdvancedInputsPage : Component
{
    public override Widget Build()
    {
        var password = UseState("");
        var selected = UseState(0);
        var date = UseState<DateTime?>(DateTime.Today);
        var time = UseState<TimeSpan?>(TimeSpan.FromHours(9));

        return ScrollView(
            Column(
                Modifier.Empty.Padding(24),
                Text("Advanced inputs"),
                PasswordField(
                    password.Value,
                    "Password",
                    value => password.Value = value),
                Select(
                    selected.Value,
                    value => selected.Value = value,
                    "Personal",
                    "Business",
                    "Education"),
                DatePicker(date.Value, value => date.Value = value),
                TimePicker(time.Value, value => time.Value = value),
                Calendar(date.Value, value => date.Value = value),
                Text($"Selected option: {selected.Value}", 14)));
    }
}
