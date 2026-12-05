using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Widgets;

MochiApplication.Create()
    .UseTheme(ThemeData.Default)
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
        var dialogOpen = UseState(false);
        var snackbarVisible = UseState(false);
        var sheetOpen = UseState(false);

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
                    () => drawerOpen.Value = !drawerOpen.Value),
                Button(
                    dialogOpen.Value ? "Close dialog" : "Open dialog",
                    () => dialogOpen.Value = !dialogOpen.Value),
                Button(
                    snackbarVisible.Value ? "Hide snackbar" : "Show snackbar",
                    () => snackbarVisible.Value = !snackbarVisible.Value),
                Button(
                    sheetOpen.Value ? "Close sheet" : "Open sheet",
                    () => sheetOpen.Value = !sheetOpen.Value)),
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
                Button("Close", () => drawerOpen.Value = false)),
            dialog: Dialog(
                dialogOpen.Value,
                "Mochi Dialog",
                () => dialogOpen.Value = false,
                Text("This dialog is hosted by Scaffold.", 16),
                Button("Close", () => dialogOpen.Value = false)),
            snackbar: Snackbar("Changes saved", snackbarVisible.Value),
            bottomSheet: BottomSheet(
                sheetOpen.Value,
                () => sheetOpen.Value = false,
                Text("Bottom sheet", 20),
                Text("This panel is anchored to the bottom.", 16),
                Button("Close", () => sheetOpen.Value = false)));
    }
}
