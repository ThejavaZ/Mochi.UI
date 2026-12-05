using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Widgets;

MochiApplication.Create()
    .UseTheme(ThemeData.Dark)
    .UseWindow(options =>
    {
        options.Title = "Mochi Dashboard";
        options.Width = 900;
        options.Height = 600;
        options.MinWidth = 640;
        options.MinHeight = 420;
    })
    .Run<AppShellPage>();

public sealed class AppShellPage : Component
{
    public override Widget Build()
    {
        var fabClicks = UseState(0);
        var selectedTab = UseState(0);
        var drawerOpen = UseState(false);

        return Scaffold(
            appBar: AppBar("Mochi Dashboard"),
            body: Column(
                Modifier.Empty.Padding(24),
                Text("Application shell"),
                Text("This content belongs to the Scaffold body.", 16),
                Card(
                    Text("Reusable dashboard surface", 16),
                    Divider(),
                    Text("Navigation and responsive shell are coming next.", 14)),
                Text($"FAB clicks: {fabClicks.Value}", 16),
                Button(
                    drawerOpen.Value ? "Close drawer" : "Open drawer",
                    () => drawerOpen.Value = !drawerOpen.Value)),
            floatingActionButton: FloatingActionButton(
                $"＋ {fabClicks.Value}",
                () => fabClicks.Value++),
            bottomBar: AdaptiveNavigation(
                selectedTab.Value,
                700,
                value => selectedTab.Value = value,
                "Home",
                "Settings",
                "Profile"),
            drawer: Drawer(
                drawerOpen.Value,
                () => drawerOpen.Value = false,
                Text("Navigation", 18),
                Button("Home", () =>
                {
                    selectedTab.Value = 0;
                    drawerOpen.Value = false;
                }),
                Button("Settings", () =>
                {
                    selectedTab.Value = 1;
                    drawerOpen.Value = false;
                }),
                Button("Close", () => drawerOpen.Value = false)));
    }
}
