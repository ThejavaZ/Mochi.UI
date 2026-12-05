using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Widgets;

namespace Mochi.UI.Tests;

public sealed class RuntimeTests
{
    [Fact]
    public void State_invalidates_a_mounted_component()
    {
        var component = new CounterComponent();
        var invalidations = 0;
        component.Invalidated += () => invalidations++;

        component.Mount();
        component.Rebuild();
        component.Increment();

        Assert.Equal(1, invalidations);
        Assert.Equal(1, component.Value);
    }

    [Fact]
    public void State_does_not_invalidate_an_unmounted_component()
    {
        var component = new CounterComponent();
        var invalidations = 0;
        component.Invalidated += () => invalidations++;

        component.Mount();
        component.Rebuild();
        component.Unmount();
        component.Increment();

        Assert.Equal(0, invalidations);
    }

    [Fact]
    public void ElementTree_reuses_elements_when_widget_types_match()
    {
        var tree = new ElementTree();
        tree.Mount(Column(Text("Before"), Button("Action", static () => { })));

        var root = tree.Root!;
        var firstChild = root.Children[0];
        var secondChild = root.Children[1];

        tree.Update(Column(Text("After"), Button("Changed", static () => { })));

        Assert.Same(root, tree.Root);
        Assert.Same(firstChild, tree.Root!.Children[0]);
        Assert.Same(secondChild, tree.Root.Children[1]);
        Assert.Equal("After", ((Text)firstChild.Widget).Value);
        Assert.Equal("Changed", ((Button)secondChild.Widget).Label);
    }

    [Fact]
    public void ElementTree_reuses_keyed_elements_when_order_changes()
    {
        var tree = new ElementTree();
        tree.Mount(Column(
            Text("Alpha").WithKey("alpha"),
            Text("Beta").WithKey("beta")));

        var alpha = tree.Root!.Children[0];
        var beta = tree.Root.Children[1];

        tree.Update(Column(
            Text("Beta updated").WithKey("beta"),
            Text("Alpha updated").WithKey("alpha")));

        Assert.Same(beta, tree.Root!.Children[0]);
        Assert.Same(alpha, tree.Root.Children[1]);
        Assert.Equal("Beta updated", ((Text)beta.Widget).Value);
        Assert.Equal("Alpha updated", ((Text)alpha.Widget).Value);
    }

    [Fact]
    public void ElementTree_rejects_duplicate_sibling_keys()
    {
        var tree = new ElementTree();
        tree.Mount(Column(Text("Initial")));

        var update = () => tree.Update(Column(
            Text("One").WithKey("duplicate"),
            Text("Two").WithKey("duplicate")));

        Assert.Throws<InvalidOperationException>(update);
    }

    [Fact]
    public void UpdateScheduler_coalesces_updates_until_the_posted_action_runs()
    {
        Action? posted = null;
        var scheduler = new UpdateScheduler(action => posted = action);
        var updates = 0;

        scheduler.Schedule(() => updates++);
        scheduler.Schedule(() => updates += 10);

        Assert.NotNull(posted);
        Assert.Equal(0, updates);

        posted!();

        Assert.Equal(10, updates);
    }

    private sealed class CounterComponent : Component
    {
        private State<int>? _state;

        public int Value => _state?.Value ?? -1;

        public override Widget Build()
        {
            _state = UseState(0);
            return Text($"Count: {_state.Value}");
        }

        public void Increment() => _state!.Value++;
    }
}
