using Avalonia.VisualTree;
using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Layout;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Anchor;
using static Mochi.UI.Controls.Widgets;

namespace Mochi.UI.Tests;

public sealed class AnchorTests
{
    private static readonly Constraints Viewport = new(0, 400, 0, 300);

    [Fact]
    public void bottom_anchors_to_parent_bottom_within_insets()
    {
        var root = Column(
            Modifier.Empty.FillMaxSize().Padding(20),
            Text("Header"),
            Bottom(Button("Confirm", () => { })));

        var node = LayoutEngine.Layout(root, Viewport);
        var button = node.Children[1];

        Assert.Equal(300 - 20 - 40, button.Bounds.Y, 1);
        Assert.True(Contained(button.Bounds, node.Bounds, 20));
    }

    [Fact]
    public void right_anchors_to_parent_right_within_insets()
    {
        var root = Row(
            Modifier.Empty.FillMaxSize().Padding(20),
            Text("Left"),
            Right(Button("Next", () => { })));

        var node = LayoutEngine.Layout(root, Viewport);
        var button = node.Children[1];

        Assert.Equal(400 - 20 - button.Bounds.Width, button.Bounds.X, 1);
        Assert.True(Contained(button.Bounds, node.Bounds, 20));
    }

    [Fact]
    public void center_centers_in_parent_content_box()
    {
        var root = Column(
            Modifier.Empty.FillMaxSize().Padding(20),
            Center(Text("Centered")));

        var node = LayoutEngine.Layout(root, Viewport);
        var label = node.Children[0];

        Assert.Equal(
            (400 - label.Bounds.Width) / 2,
            label.Bounds.X,
            1);
        Assert.Equal(
            (300 - label.Bounds.Height) / 2,
            label.Bounds.Y,
            1);
    }

    [Fact]
    public void fill_occupies_parent_content_box()
    {
        var root = Column(
            Modifier.Empty.FillMaxSize().Padding(20),
            Fill(Card(Text("Full"))));

        var node = LayoutEngine.Layout(root, Viewport);
        var card = node.Children[0];

        Assert.Equal(20, card.Bounds.X);
        Assert.Equal(20, card.Bounds.Y);
        Assert.Equal(360, card.Bounds.Width, 1);
        Assert.Equal(260, card.Bounds.Height, 1);
    }

    [Fact]
    public void fill_width_child_respects_parent_padding()
    {
        var root = Column(
            Modifier.Empty.FillMaxSize().Padding(20),
            Row(Modifier.Empty.FillMaxWidthOfParent(), Text("Left"), Right(Button("Right", () => { }))));

        var node = LayoutEngine.Layout(root, Viewport);
        var row = node.Children[0];
        var button = row.Children[1];

        Assert.Equal(20, row.Bounds.X);
        Assert.Equal(360, row.Bounds.Width, 1);
        Assert.True(row.Bounds.X + row.Bounds.Width <= node.Bounds.X + node.Bounds.Width - 20 + 1);
        Assert.True(button.Bounds.X >= 20 - 1);
        Assert.True(button.Bounds.X + button.Bounds.Width <= 380 + 1);
    }

    [Fact]
    public void text_alignment_follows_modifier_horizontal_alignment()
    {
        var renderer = new AvaloniaRenderer(ThemeData.Default);
        var tree = new ElementTree();
        tree.Mount(Center(Text("Centered")));

        var control = renderer.Render(tree.Root!, new Mochi.UI.Core.Size(400, 300));
        var label = Assert.IsType<Avalonia.Controls.TextBlock>(control);

        Assert.Equal(Avalonia.Media.TextAlignment.Center, label.TextAlignment);
    }

    [Fact]
    public void text_can_adapt_when_fill_max_width_is_requested_without_clipping()
    {
        var renderer = new AvaloniaRenderer(ThemeData.Default);
        var tree = new ElementTree();
        var root = Column(
            Modifier.Empty.FillMaxSize().Padding(20),
            Text("Adaptive label") with { Layout = Modifier.Empty.FillMaxWidthOfParent() });

        tree.Mount(root);
        var control = renderer.Render(tree.Root!, new Mochi.UI.Core.Size(400, 300));

        var label = control.GetVisualChildren().OfType<Avalonia.Controls.TextBlock>().First();
        Assert.Equal(360, label.Width, 1);
        Assert.Equal(Avalonia.Media.TextWrapping.Wrap, label.TextWrapping);
        Assert.Equal(Avalonia.Media.TextTrimming.None, label.TextTrimming);
    }

    [Fact]
    public void renderer_applies_anchored_positions_to_native_controls()
    {
        var renderer = new AvaloniaRenderer(ThemeData.Default);
        var tree = new ElementTree();
        var root = Column(
            Modifier.Empty.FillMaxSize().Padding(20),
            Text("Header"),
            Bottom(Button("Confirm", () => { })));

        tree.Mount(root);
        var control = renderer.Render(tree.Root!, new Mochi.UI.Core.Size(400, 300));

        var anchored = (Avalonia.Controls.Control)control
            .GetVisualChildren().OfType<Avalonia.Controls.Control>()
            .First(c => c is Avalonia.Controls.Button);

        Assert.Equal(240, Avalonia.Controls.Canvas.GetTop(anchored), 1);
    }

    private static bool Contained(
        Mochi.UI.Core.Rect child,
        Mochi.UI.Core.Rect parent,
        double inset)
    {
        var left = parent.X + inset;
        var top = parent.Y + inset;
        var right = parent.X + parent.Width - inset;
        var bottom = parent.Y + parent.Height - inset;

        return child.X >= left - 1 &&
               child.Y >= top - 1 &&
               child.X + child.Width <= right + 1 &&
               child.Y + child.Height <= bottom + 1;
    }
}
