using Mochi.UI.Core;

namespace Mochi.UI.Tests;

public sealed class ModifierTests
{
    [Fact]
    public void Padding_creates_uniform_insets()
    {
        var modifier = Modifier.Empty.Padding(24);

        Assert.Equal(new EdgeInsets(24, 24, 24, 24), modifier.Insets);
    }

    [Fact]
    public void Center_and_fill_size_are_composable()
    {
        var modifier = Modifier.Empty.FillMaxSize().Center();

        Assert.True(modifier.FillMaxWidth);
        Assert.True(modifier.FillMaxHeight);
        Assert.Equal(LayoutAlignment.Center, modifier.HorizontalAlignment);
        Assert.Equal(LayoutAlignment.Center, modifier.VerticalAlignment);
    }
}
