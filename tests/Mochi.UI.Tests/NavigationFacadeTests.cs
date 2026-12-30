using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Navigation;
using Mochi.UI.Runtime;

namespace Mochi.UI.Tests;

public sealed class NavigationFacadeTests
{
    [Fact]
    public void generics_register_start_goto_and_goback()
    {
        var nav = NavigationService.Controller;

        NavigationService.Register<HomePage>("/home");
        NavigationService.Register<SettingsPage>("/settings");

        Assert.True(NavigationService.Start("/home"));
        Assert.Equal("/home", NavigationService.CurrentPath);
        Assert.IsType<ComponentView>(NavigationService.BuildCurrent());

        Assert.True(NavigationService.GoTo<SettingsPage>());
        Assert.Equal("/settings", NavigationService.CurrentPath);
        Assert.IsType<ComponentView>(NavigationService.BuildCurrent());
        Assert.True(NavigationService.CanGoBack);

        Assert.True(NavigationService.GoBack());
        Assert.Equal("/home", NavigationService.CurrentPath);
        Assert.IsType<ComponentView>(NavigationService.BuildCurrent());
    }

    [Fact]
    public void goto_unregistered_page_returns_false()
    {
        Assert.False(NavigationService.GoTo<UnregisteredPage>());
    }

    private sealed class HomePage : Component
    {
        public override Widget Build() => new Text("home");
    }

    private sealed class SettingsPage : Component
    {
        public override Widget Build() => new Text("settings");
    }

    private sealed class UnregisteredPage : Component
    {
        public override Widget Build() => new Text("none");
    }
}
