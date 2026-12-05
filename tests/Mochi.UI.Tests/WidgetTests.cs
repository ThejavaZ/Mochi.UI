using Mochi.UI.Controls;
using Mochi.UI.Core;
using static Mochi.UI.Controls.Widgets;

namespace Mochi.UI.Tests;

public sealed class WidgetTests
{
    [Fact]
    public void Column_preserves_children_in_declaration_order()
    {
        var first = Text("First");
        var second = Button("Second", static () => { });

        var column = Column(first, second);

        Assert.Equal([first, second], column.Children);
        Assert.Equal([first, second], column.GetChildren());
    }

    [Fact]
    public void Layout_widgets_expose_their_children()
    {
        var children = new Widget[] { Text("One"), Text("Two") };

        Assert.Equal(children, Row(children).GetChildren());
        Assert.Equal(children, Box(children).GetChildren());
        Assert.Equal(children, Stack(children).GetChildren());
    }
}
