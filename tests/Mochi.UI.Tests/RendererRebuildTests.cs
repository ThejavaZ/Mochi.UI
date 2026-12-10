using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Widgets;

namespace Mochi.UI.Tests;

/// <summary>
/// Reproduces the rebuild crash: rendering the same element tree a second
/// time used to throw "The control ... already has a visual parent ... while
/// trying to add it as a child of ..." because Card/Drawer/Dialog recreated
/// child controls instead of reusing the cached ones.
/// </summary>
public sealed class RendererRebuildTests
{
    [Fact]
    public void rendering_the_same_tree_twice_does_not_reparent_controls()
    {
        var renderer = new AvaloniaRenderer(ThemeData.Default);
        var page = new CardPage();
        var root = Scaffold(
            topBar: AppBar("Test"),
            body: new ComponentView(page));

        var tree = new ElementTree();
        tree.Mount(root);
        var size = new Size(480, 640);

        // First render (startup)
        renderer.Render(tree.Root!, size);

        // Rebuild + second render (what happens after any UseState change)
        tree.Update(root);
        renderer.Render(tree.Root!, size);
    }

    [Fact]
    public void rebuild_after_state_change_keeps_working()
    {
        var renderer = new AvaloniaRenderer(ThemeData.Default);
        var page = new CardPage();
        var root = Scaffold(
            topBar: AppBar("Test"),
            body: new ComponentView(page));

        var tree = new ElementTree();
        tree.Mount(root);
        var size = new Size(480, 640);

        renderer.Render(tree.Root!, size);

        // The child component invalidates → app rebuilds → re-render
        page.Count.Value = 42;
        tree.Update(root);
        renderer.Render(tree.Root!, size);

        Assert.Equal(42, page.Count.Value);
    }

    private sealed class CardPage : Component
    {
        public State<int> Count { get; private set; } = null!;

        public override Widget Build()
        {
            Count = UseState(0);

            return Column(
                Modifier.Empty.FillMaxSize().Padding(24),
                Card(
                    Column(
                        Modifier.Empty.Padding(40),
                        Text("CURRENT COUNT", 13),
                        Text($"{Count.Value}", 64),
                        Button("Increment", () => Count.Value++))));
        }
    }
}
