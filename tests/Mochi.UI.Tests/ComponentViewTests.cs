using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Runtime;

namespace Mochi.UI.Tests;

public sealed class ComponentViewTests
{
    [Fact]
    public void ComponentView_mounts_child_and_returns_its_output()
    {
        var child = new LabelComponent("Hello");
        var tree = new ElementTree();
        tree.Mount(new ComponentView(child));

        var root = tree.Root!;
        var text = Assert.IsType<Text>(Assert.Single(root.Children).Widget);
        Assert.Equal("Hello", text.Value);
        Assert.True(child.IsMounted);
    }

    [Fact]
    public void child_state_change_raises_subtree_invalidated()
    {
        var child = new CounterComponent();
        var tree = new ElementTree();
        tree.Mount(new ComponentView(child));

        var raised = 0;
        tree.SubtreeInvalidated += () => raised++;

        child.Count.Value = 5;

        Assert.Equal(1, raised);
    }

    [Fact]
    public void child_state_survives_view_rebuild()
    {
        var child = new CounterComponent();
        var tree = new ElementTree();
        tree.Mount(new ComponentView(child));
        child.Count.Value = 42;

        // The parent rebuilds and creates a new ComponentView record
        // wrapping the same held instance — state must survive.
        tree.Update(new ComponentView(child));

        Assert.Equal(42, child.Count.Value);
        var text = Assert.IsType<Text>(tree.Root!.Children[0].Widget);
        Assert.Equal("42", text.Value);
    }

    [Fact]
    public void unmounted_view_detaches_from_child()
    {
        var child = new CounterComponent();
        var tree = new ElementTree();
        tree.Mount(new ComponentView(child));

        var raised = 0;
        tree.SubtreeInvalidated += () => raised++;
        tree.Unmount();

        child.Count.Value = 9;

        Assert.Equal(0, raised);
        Assert.False(child.IsMounted);
    }

    [Fact]
    public void swapping_hosted_component_unmounts_previous()
    {
        var first = new CounterComponent();
        var second = new LabelComponent("Second");
        var tree = new ElementTree();
        tree.Mount(new ComponentView(first));

        tree.Update(new ComponentView(second));

        Assert.False(first.IsMounted);
        Assert.True(second.IsMounted);
        var text = Assert.IsType<Text>(tree.Root!.Children[0].Widget);
        Assert.Equal("Second", text.Value);
    }

    [Fact]
    public void nested_views_reach_their_children()
    {
        var inner = new LabelComponent("Inner");
        var tree = new ElementTree();
        tree.Mount(new ComponentView(new WrapperComponent(inner)));

        var wrapperElement = tree.Root!.Children[0];
        var text = Assert.IsType<Text>(wrapperElement.Children[0].Widget);
        Assert.Equal("Inner", text.Value);
        Assert.True(inner.IsMounted);
    }

    private sealed class LabelComponent(string label) : Component
    {
        public override Widget Build() => new Text(label);
    }

    private sealed class CounterComponent : Component
    {
        public State<int> Count { get; private set; } = null!;

        public override Widget Build()
        {
            Count = UseState(0);
            return new Text(Count.Value.ToString());
        }
    }

    private sealed class WrapperComponent(Component inner) : Component
    {
        public override Widget Build() => new ComponentView(inner);
    }
}
