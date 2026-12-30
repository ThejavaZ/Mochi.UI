using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Widgets;

namespace Mochi.UI.Tests;

public sealed class ReconciliationKeyTests
{
    [Fact]
    public void children_are_reused_by_key_when_reordered()
    {
        var tree = new ElementTree();
        tree.Mount(Items(["A", "B", "C"]));

        var byKey = new Dictionary<string, Element>();
        foreach (var element in tree.Root!.Children)
        {
            byKey[element.Widget.Key!] = element;
        }

        tree.Update(Items(["C", "A", "B"]));

        Assert.Equal(3, tree.Root!.Children.Count);
        Assert.Same(byKey["C"], tree.Root.Children[0]);
        Assert.Same(byKey["A"], tree.Root.Children[1]);
        Assert.Same(byKey["B"], tree.Root.Children[2]);
    }

    private static Widget Items(string[] keys) =>
        Column(keys.Select(k => Text(k) with { Key = k }).ToArray());
}
