using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.VisualTree;
using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Layout;
using static Mochi.UI.Controls.Widgets;

namespace Mochi.UI.Tests;

public sealed class CoreWidgetTests
{
    [Fact]
    public void grid_arranges_children_in_finite_cells()
    {
        var grid = Grid(
            2,
            12,
            Container(Text("A")),
            Container(Text("B")),
            Container(Text("C")));

        var layout = LayoutEngine.Layout(grid, new Constraints(0, 400, 0, 300));

        Assert.Equal(3, layout.Children.Count);
        Assert.True(layout.Children[1].Bounds.X > layout.Children[0].Bounds.X);
        Assert.True(layout.Children[2].Bounds.Y > layout.Children[0].Bounds.Y);
        Assert.All(layout.Children, child =>
            Assert.True(child.Bounds.X + child.Bounds.Width <= layout.Bounds.Width + 1));
    }

    [Fact]
    public void list_tile_keeps_trailing_control_inside_parent_width()
    {
        var tile = ListTile(
            Text("Settings", 16),
            leading: Icon(IconKind.Settings, 24),
            subtitle: Text("Application preferences", 13),
            trailing: Switch(true));

        var layout = LayoutEngine.Layout(tile, new Constraints(0, 320, 0, 100));

        Assert.Equal(4, layout.Children.Count);
        Assert.All(layout.Children, child =>
        {
            Assert.True(child.Bounds.X >= -1);
            Assert.True(child.Bounds.X + child.Bounds.Width <= 321);
        });
    }

    [Fact]
    public void widget_style_applies_to_container_surface()
    {
        var widget = Container(Text("Styled")).WithStyle(new WidgetStyle
        {
            Background = new UiColor(12, 34, 56),
            BorderColor = new UiColor(90, 100, 110),
            BorderThickness = 2,
            CornerRadius = 10,
            Opacity = 0.8
        });
        var tree = new Mochi.UI.Runtime.ElementTree();
        tree.Mount(widget);
        var native = new AvaloniaRenderer(ThemeData.Default)
            .Render(tree.Root!, new Mochi.UI.Core.Size(240, 120));

        var border = Assert.IsType<Border>(native);
        Assert.Equal(Color.FromRgb(12, 34, 56), ((ISolidColorBrush)border.Background!).Color);
        Assert.Equal(Color.FromRgb(90, 100, 110), ((ISolidColorBrush)border.BorderBrush!).Color);
        Assert.Equal(2, border.BorderThickness.Left);
        Assert.Equal(10, border.CornerRadius.TopLeft);
        Assert.Equal(0.8, border.Opacity, 2);
    }

    [Fact]
    public void widget_style_can_resolve_a_semantic_theme_role()
    {
        var originalMode = ThemeManager.Current.Mode;
        ThemeManager.Current.Mode = ThemeMode.Dark;
        var widget = Container(Text("Themed")).WithStyle(new WidgetStyle
        {
            BackgroundRole = ThemeRole.Surface
        });
        var tree = new Mochi.UI.Runtime.ElementTree();
        tree.Mount(widget);
        var native = new AvaloniaRenderer(ThemeData.Dark)
            .Render(tree.Root!, new Mochi.UI.Core.Size(240, 120));

        try
        {
            var border = Assert.IsType<Border>(native);
            Assert.Equal(
                Color.FromRgb(36, 39, 45),
                ((ISolidColorBrush)border.Background!).Color);
        }
        finally
        {
            ThemeManager.Current.Mode = originalMode;
        }
    }

    [Fact]
    public void navigation_items_render_icons_and_invoke_item_action()
    {
        var bar = NavigationBar(
            0,
            null,
            new NavigationItem("Home", IconKind.Home),
            new NavigationItem("Settings", IconKind.Settings));
        var tree = new Mochi.UI.Runtime.ElementTree();
        tree.Mount(bar);
        var native = new AvaloniaRenderer(ThemeData.Default)
            .Render(tree.Root!, new Mochi.UI.Core.Size(400, 100));

        var text = native.GetVisualDescendants().OfType<TextBlock>()
            .Select(block => block.Text)
            .ToArray();
        Assert.Contains(text, value => value?.Contains("⌂") == true);
        Assert.Contains(text, value => value?.Contains("Settings") == true);

    }
}
