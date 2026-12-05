using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Widgets;

MochiApplication.Create()
    .UseTheme(ThemeData.Default)
    .Run<ReconciliationPage>();

public sealed class ReconciliationPage : Component
{
    public override Widget Build()
    {
        var items = UseState(new[] { "First item", "Second item" });

        return Column(
            Modifier.Empty
                .FillMaxSize()
                .Padding(24)
                .Center(),
            Text("Element reconciliation"),
            Text($"Items: {items.Value.Length}", 16),
            Row(
                Button("Add item", () =>
                    items.Value =
                    [
                        .. items.Value,
                        $"Item {items.Value.Length + 1}"
                    ]),
                Button("Remove item", () =>
                    items.Value = items.Value.Length > 0
                        ? items.Value[..^1]
                        : items.Value),
                Button("Reverse", () =>
                    items.Value = items.Value.Reverse().ToArray())),
            Column(
                items.Value
                    .Select(item => Text(item, 18).WithKey(item))
                    .ToArray()));
    }
}
