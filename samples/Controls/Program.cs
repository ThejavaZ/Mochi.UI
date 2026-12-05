using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Widgets;

MochiApplication.Create()
    .UseTheme(ThemeData.Default)
    .Run<ControlsPage>();

public sealed class ControlsPage : Component
{
    public override Widget Build()
    {
        var accepted = UseState(false);
        var notifications = UseState(true);
        var dialogOpen = UseState(false);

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
            ProgressBar(65, 100),
            Card(
                Text("Card content", 16),
                Divider(),
                Text("Reusable surface", 14)),
            ListView(
                Enumerable.Range(1, 8)
                    .Select(index => (Widget)Text($"List item {index}", 14))
                    .ToArray()),
            Button("Open dialog", () => dialogOpen.Value = true),
            Dialog(
                dialogOpen.Value,
                "Confirmation",
                Text("This is an inline dialog.", 14),
                Button("Close", () => dialogOpen.Value = false)),
            Alert("Settings loaded", "Success"),
            Snackbar("Changes saved"),
            ProgressRing(true, 28),
            Tooltip("This is an inline tooltip", Text("Hover target", 14)),
            Text($"Accepted: {accepted.Value}", 16),
            Text($"Notifications: {notifications.Value}", 16));
    }
}
