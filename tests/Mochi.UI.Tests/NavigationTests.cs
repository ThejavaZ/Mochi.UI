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

    [Fact]
    public void Navigation_controller_resolves_route_parameters()
    {
        var navigation = new NavigationController();
        navigation.Register(new RouteDefinition(
            "/profile/{id}",
            context => new Text(context.Parameters["id"])));
        navigation.Start("/profile/42");

        Assert.Equal("42", navigation.CurrentParameters["id"]);
        Assert.Equal("42", ((Text)navigation.BuildCurrent()).Value);
    }

    [Fact]
    public void Navigation_controller_resolves_query_parameters()
    {
        var navigation = new NavigationController();
        navigation.Register(new RouteDefinition(
            "/search",
            context => new Text(context.QueryParameters["query"])));
        navigation.Start("/search?query=mochi&page=2");

        Assert.Equal("mochi", navigation.CurrentQueryParameters["query"]);
        Assert.Equal("2", navigation.CurrentQueryParameters["page"]);
        Assert.Equal("mochi", ((Text)navigation.BuildCurrent()).Value);
    }

    [Fact]
    public void Navigation_controller_registers_nested_route_groups()
    {
        var navigation = new NavigationController();
        navigation.Group("/dashboard", dashboard =>
        {
            dashboard.Map("", () => new Text("Dashboard"));
            dashboard.Group("/account", account =>
                account.Map("/profile", () => new Text("Profile")));
        });

        navigation.Start("/dashboard/account/profile");

        Assert.Equal("Profile", ((Text)navigation.BuildCurrent()).Value);
    }
}
