using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Flow;
using static Mochi.UI.Controls.Widgets;

namespace Mochi.UI.Tests;

public sealed class FlowTests
{
    [Fact]
    public void if_returns_then_or_else_or_empty_spacer()
    {
        Assert.IsType<Text>(If(true, Text("yes"), Text("no")));
        Assert.Equal("yes", Assert.IsType<Text>(If(true, Text("yes"), Text("no"))).Value);
        Assert.Equal("no", Assert.IsType<Text>(If(false, Text("yes"), Text("no"))).Value);
        Assert.IsType<Spacer>(If(false, Text("yes")));
    }

    [Fact]
    public void foreach_assigns_stable_keys()
    {
        var widgets = ForEach(
            new[] { "a", "b", "c" },
            (item, index) => Text($"{index}:{item}"),
            keySelector: item => item);

        Assert.Equal(3, widgets.Length);
        Assert.Equal(["a", "b", "c"], widgets.Select(w => w.Key));
    }

    [Fact]
    public void for_keys_by_index_and_handles_negative_count()
    {
        var widgets = For(3, i => Text($"item {i}"));

        Assert.Equal(["0", "1", "2"], widgets.Select(w => w.Key));
        Assert.Empty(For(-1, i => Text($"{i}")));
    }

    [Fact]
    public void when_selects_matching_branch_or_empty()
    {
        Assert.Equal(
            "loading",
            Assert.IsType<Text>(When("loading",
                ("loading", Text("loading")),
                ("done", Text("done")))).Value);

        Assert.Equal(
            "done",
            Assert.IsType<Text>(When("done",
                ("loading", Text("loading")),
                ("done", Text("done")))).Value);

        Assert.IsType<Spacer>(When("unknown", ("loading", Text("loading"))));
    }

    [Fact]
    public void foreach_keys_reuse_elements_when_collection_is_reordered()
    {
        var tree = new ElementTree();
        tree.Mount(Column(ForEach(
            ["a", "b"],
            item => Text(item),
            keySelector: item => item)));

        var first = tree.Root!.Children[0];
        var second = tree.Root.Children[1];

        tree.Update(Column(ForEach(
            ["b", "a"],
            item => Text(item),
            keySelector: item => item)));

        Assert.Same(second, tree.Root!.Children[0]);
        Assert.Same(first, tree.Root.Children[1]);
    }
}
