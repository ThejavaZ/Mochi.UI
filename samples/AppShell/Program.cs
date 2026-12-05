using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Widgets;

MochiApplication.Create()
    .UseTheme(ThemeData.Dark)
    .Run<AppShellPage>();

public sealed class AppShellPage : Component
{
    public override Widget Build() =>
        Scaffold(
            appBar: AppBar("Mochi Dashboard"),
            body: Column(
                Modifier.Empty.Padding(24),
                Text("Application shell"),
                Text("This content belongs to the Scaffold body.", 16),
                Card(
                    Text("Reusable dashboard surface", 16),
                    Divider(),
                    Text("Navigation and responsive shell are coming next.", 14))),
            floatingActionButton: FloatingActionButton(
                "＋",
                () => Console.WriteLine("FAB clicked")),
            bottomBar: Row(
                Modifier.Empty.Padding(12),
                Text("Home"),
                Spacer(24),
                Text("Settings")));
}
