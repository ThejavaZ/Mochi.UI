using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Widgets;

MochiApplication.Create()
    .UseTheme(ThemeData.Default)
    .Run<HelloPage>();

public sealed class HelloPage : Component
{
    public override Widget Build() =>
        Column(
            Modifier.Empty
                .FillMaxSize()
                .Center(),
            Text("Hello from Mochi UI"));
}
