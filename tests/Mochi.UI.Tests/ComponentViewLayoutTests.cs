using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Layout;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Widgets;

namespace Mochi.UI.Tests;

/// <summary>
/// Guards the element-tree ↔ layout-tree pairing: ApplyLayout walks both
/// trees index-for-index, so any structural divergence crashes the renderer
/// with KeyNotFoundException.
/// </summary>
public sealed class ComponentViewLayoutTests
{
    [Fact]
    public void scaffold_with_component_view_keeps_trees_aligned()
    {
        var page = new SimplePage();
        var root = Scaffold(
            topBar: AppBar("Test"),
            body: new ComponentView(page));

        var tree = new ElementTree();
        tree.Mount(root);

        var layout = LayoutEngine.Layout(root, new Constraints(0, 800, 0, 600));

        AssertAligned(tree.Root!, layout);
    }

    [Fact]
    public void nested_component_view_keeps_trees_aligned()
    {
        var root = Column(
            Modifier.Empty.FillMaxSize(),
            new ComponentView(new SimplePage()),
            Text("footer"));

        var tree = new ElementTree();
        tree.Mount(root);

        var layout = LayoutEngine.Layout(root, new Constraints(0, 800, 0, 600));

        AssertAligned(tree.Root!, layout);
    }

    [Fact]
    public void component_view_layout_mirrors_child_bounds()
    {
        var root = new ComponentView(new SimplePage());

        var layout = LayoutEngine.Layout(root, new Constraints(0, 800, 0, 600));

        Assert.Equal(root, layout.Widget);
        var child = Assert.Single(layout.Children);
        Assert.IsType<Column>(child.Widget);
        // The child is laid at the origin inside the transparent container
        Assert.Equal(0, child.Bounds.X);
        Assert.Equal(0, child.Bounds.Y);
    }

    private static void AssertAligned(Element element, LayoutNode node)
    {
        // Any divergence here would crash AvaloniaRenderer.ApplyLayout with
        // KeyNotFoundException when it walks both trees index-for-index.
        Assert.Equal(node.Children.Count, element.Children.Count);

        for (var index = 0; index < element.Children.Count; index++)
        {
            AssertAligned(element.Children[index], node.Children[index]);
        }
    }

    private sealed class SimplePage : Component
    {
        public override Widget Build() =>
            Column(
                Modifier.Empty.FillMaxSize().Padding(24),
                Text("Hello"),
                Button("Go", () => { }));
    }
}
