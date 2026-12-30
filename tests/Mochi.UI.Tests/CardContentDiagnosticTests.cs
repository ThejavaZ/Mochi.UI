using ATextTrimming = global::Avalonia.Media.TextTrimming;
using ATextWrapping = global::Avalonia.Media.TextWrapping;
using AControls = global::Avalonia.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;
using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Layout;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Anchor;
using static Mochi.UI.Controls.Widgets;

namespace Mochi.UI.Tests;

/// <summary>
/// Guards the Flutter-like layout contract:
/// - every widget receives a finite size (no NaN),
/// - Card sizes to its content and keeps ALL of its children inside its bounds,
/// - no control is recreated on rebuild (stable visual identity),
/// - rebuilds are idempotent.
/// </summary>
public sealed class CardContentDiagnosticTests
{
    [Fact]
    public void default_text_never_clips_centered_in_card()
    {
        var (native, _, _, root) = RenderCounterTemplate();

        var label = FindText(native, "CURRENT COUNT");
        Assert.NotNull(label);
        Assert.Equal(ATextWrapping.Wrap, label.TextWrapping);
        Assert.Equal(ATextTrimming.None, label.TextTrimming);
        Assert.True(
            double.IsFinite(label.Width) && label.Width > 0,
            "layout must give visible text a finite width to wrap inside");

        var layout = Mochi.UI.Layout.LayoutEngine.Layout(
            root,
            new Constraints(0, 480, 0, 680));
        var node = FindLayoutNode(layout, w => w is Text { Value: "CURRENT COUNT" });
        Assert.NotNull(node);
        Assert.True(
            node.Bounds.Width >= "CURRENT COUNT".Length * 13 * 0.62 * 1.1,
            "layout underestimates text width and would clip it");
    }

    private static Mochi.UI.Layout.LayoutNode? FindLayoutNode(
        Mochi.UI.Layout.LayoutNode node,
        Func<Widget, bool> predicate)
    {
        if (predicate(node.Widget)) return node;
        foreach (var child in node.Children)
        {
            var found = FindLayoutNode(child, predicate);
            if (found is not null) return found;
        }
        return null;
    }

    [Fact]
    public void long_visible_text_wraps_inside_parent_content_box()
    {
        var renderer = new AvaloniaRenderer(ThemeData.Default);
        var tree = new ElementTree();
        var root = Column(
            Modifier.Empty.FillMaxSize().Padding(24),
            Card(
                Column(
                    Modifier.Empty.Padding(20),
                    Text("Fill = FillMaxSize + Expanded + Stretch — a long adaptive label"))));

        tree.Mount(root);
        var native = renderer.Render(tree.Root!, new Mochi.UI.Core.Size(480, 680));

        var label = FindText(native, "Fill = FillMaxSize + Expanded + Stretch — a long adaptive label");
        Assert.NotNull(label);
        Assert.Equal(ATextWrapping.Wrap, label.TextWrapping);
        Assert.Equal(ATextTrimming.None, label.TextTrimming);

        // Parent Card content box is 480 - 48 (column padding) - 40 (card padding) = 392
        Assert.True(label.Width <= 393, $"label width {label.Width} escapes the card content box");
    }

    [Fact]
    public void cached_controls_have_finite_sizes()
    {
        var (_, renderer, _, _) = RenderCounterTemplate();

        var bad = renderer.Controls
            .Where(kv => kv.Key.Widget is not Text { Overflow: TextOverflow.Visible })
            .Select(kv => kv.Value)
            .Where(c => c is not AControls.Button)
            .Where(c => double.IsNaN(c.Width) || double.IsNaN(c.Height))
            .Select(c => $"{c.GetType().Name} ({c.Width}x{c.Height})")
            .ToArray();

        Assert.Empty(bad);
    }

    [Fact]
    public void card_content_lives_inside_the_card_border()
    {
        var (native, _, _, _) = RenderCounterTemplate();

        var card = AllControls(native).FirstOrDefault(c =>
            c is Border { CornerRadius: { TopLeft: 12 } });

        Assert.NotNull(card);
        Assert.True(double.IsFinite(card.Width) && card.Width > 0, "card has no width");
        Assert.True(double.IsFinite(card.Height) && card.Height > 0, "card has no height");

        var cardOrigin = AbsPosition(card);
        var cardCanvas = ((Border)card).Child as Canvas;
        Assert.NotNull(cardCanvas);

        // Every direct child of the card's Canvas must be contained by the card.
        foreach (var child in cardCanvas.Children)
        {
            var origin = AbsPosition(child);
            var width = double.IsFinite(child.Width) ? child.Width : 0;
            var height = double.IsFinite(child.Height) ? child.Height : 0;

            Assert.True(
                origin.X >= cardOrigin.X - 1 &&
                origin.X + width <= cardOrigin.X + card.Width + 1,
                $"child {child.GetType().Name} X=[{origin.X:F1}..{origin.X + width:F1}] " +
                $"outside card X=[{cardOrigin.X:F1}..{cardOrigin.X + card.Width:F1}]");

            Assert.True(
                origin.Y >= cardOrigin.Y - 1 &&
                origin.Y + height <= cardOrigin.Y + card.Height + 1,
                $"child {child.GetType().Name} Y=[{origin.Y:F1}..{origin.Y + height:F1}] " +
                $"outside card Y=[{cardOrigin.Y:F1}..{cardOrigin.Y + card.Height:F1}]");
        }

        // And the actual text must be present.
        Assert.NotNull(FindText(native, "CURRENT COUNT"));
        Assert.NotNull(FindText(native, "0"));
        Assert.NotNull(FindText(native, "Press Increment to count up"));
    }

    [Fact]
    public void settings_row_children_never_escape_the_card()
    {
        var renderer = new AvaloniaRenderer(ThemeData.Default);
        var tree = new ElementTree();
        var root = Column(
            Modifier.Empty.FillMaxSize().Padding(24),
            Text("Settings", 28).WithWeight(FontWeight.Bold),
            Spacer(16),
            Card(
                Column(
                    Modifier.Empty.Padding(16),
                    Row(
                        Text("Dark mode", 16),
                        Spacer(16),
                        Switch(true, "")),
                    Spacer(12),
                    Row(
                        Text("Follow system theme", 16),
                        Spacer(16),
                        Switch(true, "")),
                    Spacer(12),
                    Row(
                        Text("Notifications", 16),
                        Spacer(16),
                        Switch(true, "")))));

        tree.Mount(root);
        var native = renderer.Render(tree.Root!, new Mochi.UI.Core.Size(370, 680));

        var card = AllControls(native).FirstOrDefault(c =>
            c is Border { CornerRadius: { TopLeft: 12 } });
        Assert.NotNull(card);
        var cardOrigin = AbsPosition(card);
        var cardCanvas = Assert.IsType<Canvas>(((Border)card).Child);

        foreach (var child in cardCanvas.Children)
        {
            var origin = AbsPosition(child);
            var width = double.IsFinite(child.Width) ? child.Width : 0;
            Assert.True(
                origin.X >= cardOrigin.X - 1 &&
                origin.X + width <= cardOrigin.X + card.Width + 1,
                $"child {child.GetType().Name} X=[{origin.X:F1}..{origin.X + width:F1}] " +
                $"escapes card X=[{cardOrigin.X:F1}..{cardOrigin.X + card.Width:F1}]");
        }
    }

    [Fact]
    public void anchored_switches_align_to_the_same_right_edge_inside_card()
    {
        var renderer = new AvaloniaRenderer(ThemeData.Default);
        var tree = new ElementTree();
        var root = Column(
            Modifier.Empty.FillMaxSize().Padding(24),
            Text("Settings", 28).WithWeight(FontWeight.Bold),
            Spacer(16),
            Card(
                Column(
                    Modifier.Empty.Padding(16),
                    Row(
                        Modifier.Empty.FillMaxWidthOfParent(),
                        Text("Dark mode", 16),
                        Right(Switch(true, ""))),
                    Spacer(12),
                    Row(
                        Modifier.Empty.FillMaxWidthOfParent(),
                        Text("Follow system theme", 16),
                        Right(Switch(true, ""))),
                    Spacer(12),
                    Row(
                        Modifier.Empty.FillMaxWidthOfParent(),
                        Text("Notifications", 16),
                        Right(Switch(true, ""))))));

        tree.Mount(root);
        var native = renderer.Render(tree.Root!, new Mochi.UI.Core.Size(370, 680));

        var card = AllControls(native).FirstOrDefault(c =>
            c is Border { CornerRadius: { TopLeft: 12 } });
        Assert.NotNull(card);
        var cardOrigin = AbsPosition(card);
        var cardCanvas = Assert.IsType<Canvas>(((Border)card).Child);

        var switches = AllControls(card)
            .Where(c => c.GetType().Name.Contains("ToggleSwitch"))
            .ToArray();
        Assert.Equal(3, switches.Length);

        var rightEdges = switches
            .Select(s => AbsPosition(s).X + (double.IsFinite(s.Width) ? s.Width : 0))
            .ToArray();
        Assert.All(rightEdges, edge =>
            Assert.True(edge <= cardOrigin.X + card.Width + 1,
                $"switch right edge {edge:F1} escapes card {cardOrigin.X + card.Width:F1}"));
        Assert.Equal(rightEdges[0], rightEdges[1], 2);
        Assert.Equal(rightEdges[0], rightEdges[2], 2);
    }

    [Fact]
    public void rebuild_keeps_cached_control_identity()
    {
        var (_, renderer, tree, root) = RenderCounterTemplate();
        var before = renderer.Controls.ToDictionary(kv => kv.Key, kv => kv.Value);

        tree.Update(root);
        renderer.Render(tree.Root!, new Mochi.UI.Core.Size(480, 680));

        Assert.Equal(before.Count, renderer.Controls.Count);
        foreach (var (element, control) in before)
        {
            Assert.Same(control, renderer.Controls[element]);
        }
    }

    private static (AControls.Control Native, AvaloniaRenderer Renderer, ElementTree Tree, Widget Root)
        RenderCounterTemplate()
    {
        var renderer = new AvaloniaRenderer(ThemeData.Default);
        var page = new CounterPage();
        var root = Scaffold(
            topBar: AppBar("Proof").WithCenterTitle(),
            body: new ComponentView(page),
            bottomBar: NavigationBar(0, null, "Counter", "Settings"));

        var tree = new ElementTree();
        tree.Mount(root);

        // Initial hardcoded viewport, then the real window size on SizeChanged.
        renderer.Render(tree.Root!, new Mochi.UI.Core.Size(480, 320));
        tree.Update(root);
        var native = renderer.Render(tree.Root!, new Mochi.UI.Core.Size(480, 680));

        return (native, renderer, tree, root);
    }

    private static IEnumerable<AControls.Control> AllControls(AControls.Control root)
    {
        yield return root;
        foreach (var child in root.GetVisualChildren().OfType<AControls.Control>())
        {
            foreach (var descendant in AllControls(child))
            {
                yield return descendant;
            }
        }
    }

    private static (double X, double Y) AbsPosition(AControls.Control control)
    {
        double x = 0, y = 0;
        var current = control;
        while (current.Parent is AControls.Control parent)
        {
            x += Finite(Canvas.GetLeft(current));
            y += Finite(Canvas.GetTop(current));
            current = parent;
        }

        return (x, y);
    }

    private static double Finite(double value) => double.IsNaN(value) ? 0 : value;

    private static TextBlock? FindText(AControls.Control root, string text)
    {
        if (root is TextBlock { Text: var value } tb && value == text)
        {
            return tb;
        }

        foreach (var child in root.GetVisualChildren().OfType<AControls.Control>())
        {
            var found = FindText(child, text);
            if (found is not null)
            {
                return found;
            }
        }

        return null;
    }

    private sealed class CounterPage : Component
    {
        public override Widget Build()
        {
            var count = UseState(0);

            return Column(
                Modifier.Empty.FillMaxSize().Padding(24).Center(),
                Card(
                    Column(
                        Modifier.Empty.Padding(40).Center(),
                        Text("CURRENT COUNT", 13)
                            with { TextColor = ThemeData.Default.MutedText },
                        Spacer(8),
                        Text($"{count.Value}", 64).WithWeight(FontWeight.Bold),
                        Spacer(4),
                        Text("Press Increment to count up", 14)
                            with { TextColor = ThemeData.Default.MutedText })),
                Spacer(20),
                Row(
                    Button("Reset", () => count.Value = 0)
                        .WithVariant(ButtonVariant.Secondary),
                    Spacer(12),
                    Button("Increment", () => count.Value++)));
        }
    }
}
