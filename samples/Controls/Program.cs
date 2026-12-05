using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Widgets;

MochiApplication.Run<ControlsPage>();

public sealed class ControlsPage : Component
{
    public override Widget Build()
    {
        var accepted = UseState(false);
        var notifications = UseState(true);

        return Column(
            Modifier.Empty
                .FillMaxSize()
                .Padding(24)
                .Center(),
            Text("Controls"),
            Checkbox(
                accepted.Value,
                "Accept terms",
                value => accepted.Value = value),
        Switch(
            notifications.Value,
            "Notifications",
            value => notifications.Value = value),
            RadioButton(
                true,
                "Personal account",
                "account"),
            RadioButton(
                false,
                "Business account",
                "account"),
            Slider(
                50,
                0,
                100,
                value => { }),
            Text($"Accepted: {accepted.Value}", 16),
            Text($"Notifications: {notifications.Value}", 16));
    }
}
