using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Navigation;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Widgets;

MochiApplication.Create()
    .UseTheme(ThemeData.Dark)
    .UseWindow(options => options.Title = "Mochi Navigation")
    .Run<NavigationApp>();

public sealed class NavigationApp : Component
{
    private readonly NavigationController _navigation = new();

    public NavigationApp()
    {
        _navigation.Register(new RouteDefinition("/", Home));
        _navigation.Register(new RouteDefinition("/details", Details));
        _navigation.Register(new RouteDefinition("/settings", Settings));
        _navigation.Changed += RequestRebuild;
        _navigation.Start("/");
    }

    public override Widget Build() => _navigation.BuildCurrent();

    private Widget Home() =>
        Column(
            Modifier.Empty.Padding(24),
            Text("Home"),
            Button("Open details", () => _navigation.Push("/details")),
            Button("Settings", () => _navigation.Push("/settings")));

    private Widget Details() =>
        Column(
            Modifier.Empty.Padding(24),
            Text("Details"),
            Button("Back", () => _navigation.Pop()));

    private Widget Settings() =>
        Column(
            Modifier.Empty.Padding(24),
            Text("Settings"),
            Button("Back", () => _navigation.Pop()));
}
