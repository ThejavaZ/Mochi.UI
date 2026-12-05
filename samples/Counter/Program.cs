using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Widgets;

MochiApplication.Create()
    .UseTheme(ThemeData.Default)
    .Run<CounterPage>();

public sealed class CounterPage : Component
{
    public override Mochi.UI.Core.Widget Build()
    {
        var count = UseState(0);

        return Column(
            Modifier.Empty
                .FillMaxSize()
                .Padding(24)
                .Center(),
            Text($"Clicks: {count.Value}"),
            Row(
                Button("Increment", () => count.Value++),
                Button("Reset", () => count.Value = 0)));
    }
}
