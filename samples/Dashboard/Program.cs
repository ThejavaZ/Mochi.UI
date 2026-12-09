using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Navigation;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Widgets;

MochiApplication.Create()
    .UseTheme(ThemeData.Dark)
    .UseWindow(options =>
    {
        options.Title = "Mochi Dashboard";
        options.Width = 1024;
        options.Height = 720;
        options.MinWidth = 640;
        options.MinHeight = 480;
    })
    .Run<DashboardApp>();

public sealed class DashboardApp : Component
{
    private readonly NavigationController _nav = new();

    public DashboardApp()
    {
        _nav.Register(new RouteDefinition("/", HomePage));
        _nav.Register(new RouteDefinition(
            "/analytics",
            AnalyticsPage,
            transition: NavigationTransition.Slide));
        _nav.Register(new RouteDefinition(
            "/settings",
            SettingsPage,
            transition: NavigationTransition.Fade));
        _nav.UseNotFound(path => Text($"404: {path}"));
        _nav.Changed += RequestRebuild;
        _nav.Start("/");
    }

    public override Widget Build() =>
        Scaffold(
            appBar: AppBar("Mochi Dashboard")
                .WithActions(
                    IconButton(IconKind.Search, () => { }),
                    IconButton(IconKind.Settings, () => _nav.Push("/settings"))),
            body: _nav.BuildCurrent(),
            bottomBar: AdaptiveNavigation(
                0, 700,
                value => Navigate(value),
                "Home", "Analytics", "Settings"));

    private void Navigate(int index)
    {
        var path = index switch
        {
            0 => "/",
            1 => "/analytics",
            2 => "/settings",
            _ => "/"
        };
        if (_nav.CurrentPath != path)
        {
            _nav.Push(path);
        }
    }

    private Widget HomePage() =>
        Column(
            Modifier.Empty.Padding(24),
            Text("Dashboard", 28),
            Text("Welcome back!", 16),
            Divider(),
            Row(
                StatCard("Revenue", "$12,450", "+12%"),
                Spacer(16),
                StatCard("Users", "1,234", "+5%"),
                Spacer(16),
                StatCard("Orders", "567", "-2%")),
            Spacer(16),
            Card(
                Text("Recent Activity", 18),
                Divider(),
                Text("• User John Doe signed up", 14),
                Text("• Order #1234 shipped", 14),
                Text("• Payment received from Jane", 14)),
            Spacer(16),
            Row(
                Button("View Analytics", () => _nav.Push("/analytics")),
                Spacer(16),
                Button("Settings", () => _nav.Push("/settings"))));

    private Widget AnalyticsPage() =>
        Column(
            Modifier.Empty.Padding(24),
            Text("Analytics", 28),
            Divider(),
            Card(
                Text("Weekly Revenue", 18),
                Divider(),
                Text("Mon: $2,400", 14),
                Text("Tue: $3,100", 14),
                Text("Wed: $2,800", 14),
                Text("Thu: $4,200", 14),
                Text("Fri: $3,900", 14)),
            Spacer(16),
            Card(
                Text("Top Products", 18),
                Divider(),
                Text("1. Widget Pro - 234 sales", 14),
                Text("2. Widget Basic - 189 sales", 14),
                Text("3. Widget Lite - 98 sales", 14)),
            Spacer(16),
            Button("Back", () => _nav.Pop()));

    private Widget SettingsPage() =>
        Column(
            Modifier.Empty.Padding(24),
            Text("Settings", 28),
            Divider(),
            Card(
                Text("Appearance", 18),
                Divider(),
                Row(
                    Text("Dark Mode", 16),
                    Spacer(16),
                    Switch(true, "", null))),
            Spacer(16),
            Card(
                Text("Notifications", 18),
                Divider(),
                Row(
                    Text("Email Notifications", 16),
                    Spacer(16),
                    Switch(true, "", null)),
                Row(
                    Text("Push Notifications", 16),
                    Spacer(16),
                    Switch(false, "", null))),
            Spacer(16),
            Button("Back", () => _nav.Pop()));
}
