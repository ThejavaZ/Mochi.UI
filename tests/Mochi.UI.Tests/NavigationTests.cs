using Mochi.UI.Controls;
using Mochi.UI.Navigation;
using Mochi.UI.Core;

namespace Mochi.UI.Tests;

public sealed class NavigationTests
{
    [Fact]
    public void Navigation_controller_pushes_and_pops_routes()
    {
        var navigation = new NavigationController();
        navigation.Register(new RouteDefinition("/", () => new Text("Home")));
        navigation.Register(new RouteDefinition("/details", () => new Text("Details")));
        navigation.Start("/");

        navigation.Push("/details");

        Assert.Equal("/details", navigation.CurrentPath);
        Assert.True(navigation.CanGoBack);
        Assert.True(navigation.Pop());
        Assert.Equal("/", navigation.CurrentPath);
    }

    [Fact]
    public void Navigation_controller_rejects_unknown_routes()
    {
        var navigation = new NavigationController();

        Assert.Throws<InvalidOperationException>(() => navigation.Push("/missing"));
    }
}
