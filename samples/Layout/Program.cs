using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Widgets;

MochiApplication.Create()
    .UseTheme(ThemeData.Default)
    .Run<LayoutPage>();

public sealed class LayoutPage : Component
{
    public override Widget Build() =>
        Column(
            Modifier.Empty
                .FillMaxSize()
                .Padding(24),
            Text("Layout sample"),
            Row(
                Text("Left"),
                Spacer(32),
                Text("Right")),
            Box(
                Modifier.Empty
                    .FillMaxWidthOfParent()
                    .Padding(16),
                Stack(
                    Text("Stacked content"))));
}
