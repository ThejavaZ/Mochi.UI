using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Layout;
using static Mochi.UI.Controls.Widgets;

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
    public void LayoutEngine_stacks_column_children_vertically()
    {
        var layout = LayoutEngine.Layout(
            Column(Text("One"), Text("Two")),
            new Constraints(0, 400, 0, 400));

        Assert.Equal(2, layout.Children.Count);
        Assert.True(layout.Children[1].Bounds.Y > layout.Children[0].Bounds.Y);
    }

    [Fact]
    public void LayoutEngine_places_row_children_horizontally()
    {
        var layout = LayoutEngine.Layout(
            Row(Text("One"), Text("Two")),
            new Constraints(0, 400, 0, 400));

        Assert.Equal(2, layout.Children.Count);
        Assert.True(layout.Children[1].Bounds.X > layout.Children[0].Bounds.X);
    }

    [Fact]
    public void Expanded_column_child_receives_remaining_height()
    {
        var layout = LayoutEngine.Layout(
            Column(
                Text("Header"),
                Text("Body").WithLayout(Modifier.Empty.Expanded())),
            new Constraints(0, 300, 0, 300));

        Assert.True(layout.Children[1].Bounds.Height > layout.Children[0].Bounds.Height);
    }

    [Fact]
    public void Main_axis_center_moves_column_children_into_free_space()
    {
        var layout = LayoutEngine.Layout(
            Column(
                Modifier.Empty
                    .FillMaxHeightOfParent()
                    .Align(MainAxisAlignment.Center, CrossAxisAlignment.Start),
                Text("Centered")),
            new Constraints(0, 300, 0, 300));

        Assert.True(layout.Children[0].Bounds.Y > 0);
    }

    [Fact]
    public void Width_modifier_overrides_intrinsic_size_within_constraints()
    {
        var layout = LayoutEngine.Layout(
            Text("Small").WithLayout(Modifier.Empty.Width(200)),
            new Constraints(0, 300, 0, 100));

        Assert.Equal(200, layout.Bounds.Width);
    }

    [Fact]
    public void Scaffold_places_shell_slots_around_the_body()
    {
        var layout = LayoutEngine.Layout(
            Scaffold(
                Text("Body"),
                AppBar("Top"),
                FloatingActionButton(IconKind.Add, static () => { }),
                Text("Bottom")),
            new Constraints(0, 480, 0, 320));

        Assert.Equal(4, layout.Children.Count);
        Assert.Equal(56, layout.Children[0].Bounds.Height);
        Assert.True(layout.Children[1].Bounds.Y >= 56);
        Assert.True(layout.Children[2].Bounds.X >= 400);
        Assert.Equal(264, layout.Children[3].Bounds.Y);
    }

    [Fact]
    public void Adaptive_navigation_moves_to_a_rail_on_wide_viewports()
    {
        var layout = LayoutEngine.Layout(
            Scaffold(
                Text("Body"),
                bottomBar: AdaptiveNavigation(
                    0,
                    700,
                    null,
                    "Home",
                    "Settings")),
            new Constraints(0, 900, 0, 600));

        var railWidth = layout.Children[0].Bounds.X;
        Assert.True(railWidth >= 88, "rail must fit the longest navigation label");
        Assert.Equal(railWidth, layout.Children[1].Bounds.Width);
        Assert.Equal(0, layout.Children[1].Bounds.Y);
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
