using Avalonia.Controls;
using Avalonia.Layout;
using AGrid = Avalonia.Controls.Grid;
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
    public void uncontrolled_text_and_password_fields_keep_typed_text_after_rebuild()
    {
        var tree = new ElementTree();
        tree.Mount(Column(
            TextField("", "Email"),
            PasswordField("", "Password")));
        var renderer = new AvaloniaRenderer(ThemeData.Default);
        var root = renderer.Render(tree.Root!, new Mochi.UI.Core.Size(400, 300));

        var panel = Assert.IsType<Canvas>(root);
        var textPanel = Assert.IsType<StackPanel>(
            Assert.IsType<Border>(panel.Children[0]).Child!);
        var passwordPanel = Assert.IsType<StackPanel>(
            Assert.IsType<Border>(panel.Children[1]).Child!);
        var emailBox = Assert.IsType<TextBox>(textPanel.Children[1]);
        var passwordRow = Assert.IsType<Border>(passwordPanel.Children[1]);
        var passwordBox = Assert.IsType<TextBox>(
            Assert.IsType<AGrid>(passwordRow.Child!).Children[0]);

        emailBox.Text = "user@example.com";
        passwordBox.Text = "secret";

        tree.Update(tree.Root!.Widget);
        renderer.Render(tree.Root!, new Mochi.UI.Core.Size(520, 420));

        Assert.Equal("user@example.com", emailBox.Text);
        Assert.Equal("secret", passwordBox.Text);
    }

    [Fact]
    public void password_reveal_toggles_visibility_and_uses_vector_icon()
    {
        var tree = new ElementTree();
        tree.Mount(PasswordField("secret", "Password"));
        var root = new AvaloniaRenderer(ThemeData.Default)
            .Render(tree.Root!, new Mochi.UI.Core.Size(300, 120));

        var outer = Assert.IsType<Border>(root);
        var panel = Assert.IsType<StackPanel>(outer.Child!);
        var inputRow = Assert.IsType<Border>(panel.Children[1]);
        var grid = Assert.IsType<AGrid>(inputRow.Child!);
        var textBox = Assert.IsType<TextBox>(grid.Children[0]);
        var reveal = Assert.IsType<Avalonia.Controls.Button>(grid.Children[1]);

        Assert.Equal('•', textBox.PasswordChar);
        Assert.IsType<Avalonia.Controls.PathIcon>(reveal.Content);

        reveal.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(
            Avalonia.Controls.Button.ClickEvent));

        Assert.Equal('\0', textBox.PasswordChar);
    }

    [Fact]
    public void icon_buttons_render_centered_vector_geometries()
    {
        var tree = new ElementTree();
        tree.Mount(Row(Icon(IconKind.Home), IconButton(IconKind.Settings, () => { })));
        var root = new AvaloniaRenderer(ThemeData.Default)
            .Render(tree.Root!, new Mochi.UI.Core.Size(200, 80));

        var canvas = Assert.IsType<Canvas>(root);
        Assert.IsType<Avalonia.Controls.PathIcon>(canvas.Children[0]);

        var button = Assert.IsType<Avalonia.Controls.Button>(canvas.Children[1]);
        Assert.Equal(HorizontalAlignment.Center, button.HorizontalContentAlignment);
        Assert.IsType<Avalonia.Controls.PathIcon>(button.Content);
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
