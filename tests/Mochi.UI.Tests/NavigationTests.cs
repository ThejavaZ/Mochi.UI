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

    [Fact]
    public void Navigation_controller_blocks_routes_with_failed_guards()
    {
        var navigation = new NavigationController();
        var cancelled = string.Empty;
        navigation.Register(new RouteDefinition("/", () => new Text("Home")));
        navigation.Register(new RouteDefinition(
            "/admin",
            () => new Text("Admin"),
            _ => false));
        navigation.NavigationCancelled += path => cancelled = path;
        navigation.Start("/");

        var navigated = navigation.Push("/admin");

        Assert.False(navigated);
        Assert.Equal("/", navigation.CurrentPath);
        Assert.Equal("/admin", cancelled);
    }

    [Fact]
    public void Navigation_controller_publishes_route_transition()
    {
        var navigation = new NavigationController();
        navigation.Register(new RouteDefinition("/", () => new Text("Home")));
        navigation.Register(new RouteDefinition(
            "/details",
            () => new Text("Details"),
            transition: NavigationTransition.Slide));
        NavigationEvent? navigated = null;
        navigation.Navigated += value => navigated = value;
        navigation.Start("/");
        navigation.Push("/details");

        Assert.NotNull(navigated);
        Assert.Equal("/details", navigated!.To);
        Assert.Equal(NavigationTransition.Slide, navigated.Transition);
    }

    [Fact]
    public void Animated_content_preserves_transition()
    {
        var content = new AnimatedContent(
            new Text("Details"),
            NavigationTransition.Fade);

        Assert.Equal(NavigationTransition.Fade, content.Transition);
        Assert.Single(content.GetChildren());
    }

    [Fact]
    public void Navigation_controller_blocks_route_when_before_navigate_returns_false()
    {
        var navigation = new NavigationController();
        navigation.Register(new RouteDefinition("/", () => new Text("Home")));
        navigation.Register(new RouteDefinition(
            "/blocked",
            () => new Text("Blocked")));
        navigation.BeforeNavigate += (_, _) =>
            Task.FromResult(false);
        navigation.Start("/");

        var navigated = navigation.Push("/blocked");

        Assert.False(navigated);
        Assert.Equal("/", navigation.CurrentPath);
    }

    [Fact]
    public void Navigation_controller_allows_route_when_before_navigate_returns_true()
    {
        var navigation = new NavigationController();
        navigation.Register(new RouteDefinition("/", () => new Text("Home")));
        navigation.Register(new RouteDefinition(
            "/allowed",
            () => new Text("Allowed")));
        navigation.BeforeNavigate += (_, _) =>
            Task.FromResult(true);
        navigation.Start("/");

        var navigated = navigation.Push("/allowed");

        Assert.True(navigated);
        Assert.Equal("/allowed", navigation.CurrentPath);
    }

    [Fact]
    public void Navigation_controller_fires_navigation_failed_on_before_navigate_exception()
    {
        var navigation = new NavigationController();
        navigation.Register(new RouteDefinition("/", () => new Text("Home")));
        navigation.Register(new RouteDefinition(
            "/risky",
            () => new Text("Risky")));
        string? error = null;
        navigation.NavigationFailed += message => error = message;
        navigation.BeforeNavigate += (_, _) =>
            Task.FromException<bool>(new InvalidOperationException("test error"));
        navigation.Start("/");

        var navigated = navigation.Push("/risky");

        Assert.False(navigated);
        Assert.Equal("test error", error);
    }

    [Fact]
    public void Navigation_controller_saves_and_restores_stack()
    {
        var storage = new MemoryNavigationStackStorage();
        var navigation = new NavigationController();
        navigation.UseStorage(storage);
        navigation.Register(new RouteDefinition("/", () => new Text("Home")));
        navigation.Register(new RouteDefinition("/a", () => new Text("A")));
        navigation.Register(new RouteDefinition("/b", () => new Text("B")));
        navigation.Start("/");
        navigation.Push("/a");
        navigation.Push("/b");

        navigation.SaveStack();

        var restored = new NavigationController();
        restored.UseStorage(storage);
        restored.Register(new RouteDefinition("/", () => new Text("Home")));
        restored.Register(new RouteDefinition("/a", () => new Text("A")));
        restored.Register(new RouteDefinition("/b", () => new Text("B")));

        Assert.True(restored.CanRestore);
        Assert.True(restored.RestoreStack());
        Assert.Equal("/b", restored.CurrentPath);
        Assert.True(restored.CanGoBack);
    }

    [Fact]
    public void Navigation_controller_save_is_noop_without_storage()
    {
        var navigation = new NavigationController();
        navigation.Register(new RouteDefinition("/", () => new Text("Home")));
        navigation.Start("/");
        navigation.SaveStack();

        Assert.False(navigation.CanRestore);
    }

    [Fact]
    public void Navigation_controller_restore_returns_false_when_no_saved_state()
    {
        var storage = new MemoryNavigationStackStorage();
        var navigation = new NavigationController();
        navigation.UseStorage(storage);

        Assert.False(navigation.CanRestore);
        Assert.False(navigation.RestoreStack());
    }

    [Fact]
    public void Navigation_controller_restore_returns_false_when_routes_changed()
    {
        var storage = new MemoryNavigationStackStorage();
        var navigation = new NavigationController();
        navigation.UseStorage(storage);
        navigation.Register(new RouteDefinition("/", () => new Text("Home")));
        navigation.Register(new RouteDefinition("/a", () => new Text("A")));
        navigation.Start("/");
        navigation.Push("/a");
        navigation.SaveStack();

        var restored = new NavigationController();
        restored.UseStorage(storage);
        restored.Register(new RouteDefinition("/", () => new Text("Home")));
        // "/a" is not registered in the new controller.

        Assert.False(restored.RestoreStack());
    }

    [Fact]
    public void Navigation_controller_clear_saved_stack()
    {
        var storage = new MemoryNavigationStackStorage();
        var navigation = new NavigationController();
        navigation.UseStorage(storage);
        navigation.Register(new RouteDefinition("/", () => new Text("Home")));
        navigation.Start("/");
        navigation.SaveStack();

        Assert.True(navigation.CanRestore);
        navigation.ClearSavedStack();
        Assert.False(navigation.CanRestore);
    }

    [Fact]
    public void Navigation_controller_resolves_deep_link_with_leading_slash()
    {
        var navigation = new NavigationController();
        navigation.Register(new RouteDefinition("/", () => new Text("Home")));
        navigation.Register(new RouteDefinition("/dashboard", () => new Text("Dashboard")));

        Assert.Equal("/dashboard", navigation.ResolveDeepLink("/dashboard"));
    }

    [Fact]
    public void Navigation_controller_resolves_deep_link_without_leading_slash()
    {
        var navigation = new NavigationController();
        navigation.Register(new RouteDefinition("/", () => new Text("Home")));
        navigation.Register(new RouteDefinition("/dashboard", () => new Text("Dashboard")));

        Assert.Equal("/dashboard", navigation.ResolveDeepLink("dashboard"));
    }

    [Fact]
    public void Navigation_controller_resolves_deep_link_with_parameters()
    {
        var navigation = new NavigationController();
        navigation.Register(new RouteDefinition("/", () => new Text("Home")));
        navigation.Register(new RouteDefinition(
            "/profile/{id}",
            context => new Text(context.Parameters["id"])));

        Assert.Equal("/profile/42", navigation.ResolveDeepLink("/profile/42"));
    }

    [Fact]
    public void Navigation_controller_returns_null_for_unknown_deep_link()
    {
        var navigation = new NavigationController();
        navigation.Register(new RouteDefinition("/", () => new Text("Home")));

        Assert.Null(navigation.ResolveDeepLink("/unknown"));
        Assert.Null(navigation.ResolveDeepLink(""));
        Assert.Null(navigation.ResolveDeepLink(null!));
    }

    [Fact]
    public void Navigation_controller_exposes_full_history()
    {
        var navigation = new NavigationController();
        navigation.Register(new RouteDefinition("/", () => new Text("Home")));
        navigation.Register(new RouteDefinition("/a", () => new Text("A")));
        navigation.Register(new RouteDefinition("/b", () => new Text("B")));
        navigation.Start("/");
        navigation.Push("/a");
        navigation.Push("/b");

        Assert.Equal(3, navigation.History.Count);
        Assert.Equal("/", navigation.History[0]);
        Assert.Equal("/a", navigation.History[1]);
        Assert.Equal("/b", navigation.History[2]);
    }

    [Fact]
    public void Navigation_controller_history_updates_on_pop()
    {
        var navigation = new NavigationController();
        navigation.Register(new RouteDefinition("/", () => new Text("Home")));
        navigation.Register(new RouteDefinition("/a", () => new Text("A")));
        navigation.Start("/");
        navigation.Push("/a");

        Assert.Equal(2, navigation.History.Count);
        navigation.Pop();
        Assert.Single(navigation.History);
    }

    [Fact]
    public void Navigation_controller_passes_state_between_routes()
    {
        var navigation = new NavigationController();
        navigation.Register(new RouteDefinition("/", () => new Text("Home")));
        navigation.Register(new RouteDefinition(
            "/details",
            context => new Text("Details")));

        navigation.Start("/");
        navigation.SetState("/details", "selected-user-42");
        navigation.Push("/details");

        Assert.Equal("selected-user-42", navigation.GetCurrentState<string>());
    }

    [Fact]
    public void Navigation_controller_get_state_returns_default_when_not_set()
    {
        var navigation = new NavigationController();
        navigation.Register(new RouteDefinition("/", () => new Text("Home")));
        navigation.Start("/");

        Assert.Null(navigation.GetCurrentState<string>());
        Assert.Equal(0, navigation.GetCurrentState<int>());
    }

    [Fact]
    public void Navigation_controller_clear_state()
    {
        var navigation = new NavigationController();
        navigation.Register(new RouteDefinition("/", () => new Text("Home")));
        navigation.SetState("/", "some-state");

        Assert.Equal("some-state", navigation.GetCurrentState<string>());
        navigation.ClearState("/");
        Assert.Null(navigation.GetCurrentState<string>());
    }

    [Fact]
    public void Navigation_controller_fires_navigation_completed_after_navigate()
    {
        var navigation = new NavigationController();
        navigation.Register(new RouteDefinition("/", () => new Text("Home")));
        navigation.Register(new RouteDefinition("/a", () => new Text("A")));
        var completed = new List<NavigationEvent>();
        navigation.NavigationCompleted += value => completed.Add(value);
        navigation.Start("/");
        navigation.Push("/a");
        navigation.Pop();

        Assert.Equal(3, completed.Count);
        Assert.Equal("/", completed[0].To);
        Assert.Equal("/a", completed[1].To);
        Assert.Equal("/", completed[2].To);
    }

    [Fact]
    public void Navigation_controller_pop_fires_navigated()
    {
        var navigation = new NavigationController();
        navigation.Register(new RouteDefinition("/", () => new Text("Home")));
        navigation.Register(new RouteDefinition("/a", () => new Text("A")));
        NavigationEvent? navigated = null;
        navigation.Navigated += value => navigated = value;
        navigation.Start("/");
        navigation.Push("/a");
        navigated = null;
        navigation.Pop();

        Assert.NotNull(navigated);
        Assert.Equal("/a", navigated!.From);
        Assert.Equal("/", navigated.To);
    }
}
