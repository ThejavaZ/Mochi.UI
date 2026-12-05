using Mochi.UI.Core;

namespace Mochi.UI.Tests;

public sealed class ModifierTests
{
    [Fact]
    public void Constraints_clamp_sizes_to_the_available_space()
    {
        var constraints = new Constraints(
            minWidth: 100,
            maxWidth: 300,
            minHeight: 40,
            maxHeight: 200);

        var result = constraints.Constrain(new Size(500, 10));

        Assert.Equal(new Size(300, 40), result);
    }

    [Fact]
    public void Tighten_creates_fixed_constraints()
    {
        var constraints = new Constraints(0, 500, 0, 500);

        var tight = constraints.Tighten(new Size(240, 80));

        Assert.Equal(240, tight.MinWidth);
        Assert.Equal(240, tight.MaxWidth);
        Assert.Equal(80, tight.MinHeight);
        Assert.Equal(80, tight.MaxHeight);
    }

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
