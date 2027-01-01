using Avalonia.Controls;
using Avalonia.Media;
using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Layout;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Widgets;

namespace Mochi.UI.Tests;

/// <summary>
/// Regression coverage for widget styling, containment and lifecycle bugs
/// discovered before 0.1.10.
/// </summary>
public sealed class WidgetStabilityTests
{
    [Fact]
    public void widget_style_overrides_theme_defaults_on_card_and_button()
    {
        var style = new WidgetStyle
        {
            Background = new UiColor(12, 34, 56),
            BorderColor = new UiColor(90, 100, 110),
            BorderThickness = 3,
            CornerRadius = 20
        };
        var tree = new ElementTree();
        tree.Mount(Card(Text("Content")).WithStyle(style));

        var card = Assert.IsType<Border>(
            new AvaloniaRenderer(ThemeData.Default)
                .Render(tree.Root!, new Mochi.UI.Core.Size(300, 200)));

        Assert.Equal(Color.FromRgb(12, 34, 56), ((ISolidColorBrush)card.Background!).Color);
        Assert.Equal(Color.FromRgb(90, 100, 110), ((ISolidColorBrush)card.BorderBrush!).Color);
        Assert.Equal(3, card.BorderThickness.Left);
        Assert.Equal(20, card.CornerRadius.TopLeft);

        var buttonTree = new ElementTree();
        buttonTree.Mount(
            Button("Save", () => { })
                .WithStyle(new WidgetStyle { Background = new UiColor(10, 20, 30) }));
        var button = Assert.IsType<Avalonia.Controls.Button>(
            new AvaloniaRenderer(ThemeData.Default)
                .Render(buttonTree.Root!, new Mochi.UI.Core.Size(200, 80)));
        Assert.Equal(Color.FromRgb(10, 20, 30), ((ISolidColorBrush)button.Background!).Color);
    }

    [Fact]
    public void text_specific_colors_take_precedence_over_widget_style()
    {
        var tree = new ElementTree();
        tree.Mount(
            Text("Colored")
                .WithTextColor(new UiColor(200, 10, 20))
                .WithStyle(new WidgetStyle { Foreground = new UiColor(1, 2, 3) }));

        var label = Assert.IsType<TextBlock>(
            new AvaloniaRenderer(ThemeData.Default)
                .Render(tree.Root!, new Mochi.UI.Core.Size(200, 80)));

        Assert.Equal(Color.FromRgb(200, 10, 20), ((ISolidColorBrush)label.Foreground!).Color);
    }

    [Fact]
    public void grid_without_parent_width_never_emits_infinite_child_bounds()
    {
        var layout = LayoutEngine.Layout(
            Grid(2, 12, Text("A long adaptive label"), Text("B")),
            new Constraints(0, double.PositiveInfinity, 0, double.PositiveInfinity));

        Assert.All(layout.Children, child =>
        {
            Assert.True(double.IsFinite(child.Bounds.Width));
            Assert.True(child.Bounds.Width > 0);
        });
    }

    [Fact]
    public void labeled_controls_reserve_space_for_their_labels()
    {
        var layout = LayoutEngine.Layout(
            Column(
                Switch(true, "Enable notifications"),
                Checkbox(true, "Accept the terms and conditions"),
                RadioButton(false, "Option with a longer label", "group")),
            new Constraints(0, 480, 0, 300));

        Assert.True(layout.Children[0].Bounds.Width > 44);
        Assert.True(layout.Children[1].Bounds.Width > 160);
        Assert.True(layout.Children[2].Bounds.Width > 160);
    }

    [Fact]
    public void error_boundary_renders_child_inside_its_canvas_owner()
    {
        var tree = new ElementTree();
        tree.Mount(ErrorBoundary(Text("Protected")));
        var native = new AvaloniaRenderer(ThemeData.Default)
            .Render(tree.Root!, new Mochi.UI.Core.Size(240, 100));

        var border = Assert.IsType<Border>(native);
        var canvas = Assert.IsType<Canvas>(border.Child);
        Assert.Single(canvas.Children);
        Assert.Equal("Protected", Assert.IsType<TextBlock>(canvas.Children[0]).Text);
    }

    [Fact]
    public void selectable_text_style_uses_selectable_text_block()
    {
        var tree = new ElementTree();
        tree.Mount(
            Text("Select me")
                .WithTextStyle(new TextStyle { Selectable = true }));

        var native = new AvaloniaRenderer(ThemeData.Default)
            .Render(tree.Root!, new Mochi.UI.Core.Size(240, 100));

        Assert.IsType<Avalonia.Controls.SelectableTextBlock>(native);
    }
}
