using Mochi.UI.Controls;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Widgets;

MochiApplication.Run<CounterPage>();

public sealed class CounterPage : Component
{
    public override Mochi.UI.Core.Widget Build()
    {
        var count = UseState(0);

        return Column(
            Text($"Clicks: {count.Value}"),
            Button("Increment", () => count.Value++));
    }
}
