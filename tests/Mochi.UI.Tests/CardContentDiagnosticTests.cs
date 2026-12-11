using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;
using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Widgets;

namespace Mochi.UI.Tests;

/// <summary>
/// Dumps the native control tree for the counter template so misplacement
/// of Card content can be traced to the exact parent/position.
/// </summary>
public sealed class CardContentDiagnosticTests
{
    [Fact]
    public void card_content_lives_inside_the_card_border()
    {
        var renderer = new AvaloniaRenderer(ThemeData.Default);
        var page = new CounterPage();
        var root = Scaffold(
            topBar: AppBar("Proof").WithCenterTitle(),
            body: new ComponentView(page),
            bottomBar: NavigationBar(0, null, "Counter", "Settings"));

        var tree = new ElementTree();
        tree.Mount(root);

        // The app renders first with a hardcoded (480,320) viewport in
        // OnFrameworkInitializationCompleted, then rebuilds at the real
        // window size on SizeChanged — mirror that sequence.
        var native = renderer.Render(tree.Root!, new Mochi.UI.Core.Size(480, 320));
        tree.Update(root);
        native = renderer.Render(tree.Root!, new Mochi.UI.Core.Size(480, 680));

        var label = FindText(native, "CURRENT COUNT");
        Assert.NotNull(label);

        var chain = Ancestors(label).ToList();
        var dump = string.Join(
            "\n",
            chain.Select(c =>
                $"    {c.GetType().Name} pos=({Canvas.GetLeft(c)},{Canvas.GetTop(c)}) " +
                $"size=({c.Width},{c.Height})"));

        var insideCard = chain.Any(c =>
            c is Border { CornerRadius: { TopLeft: 12 } });

        Assert.True(
            insideCard,
            "CURRENT COUNT is NOT inside the Card border. Ancestor chain:\n" + dump);

        // Also verify the label sits within the card's bounds
        var card = chain.First(c => c is Border { CornerRadius: { TopLeft: 12 } });
        var cardPos = AbsPosition(card);
        var labelPos = AbsPosition(label);
        Assert.True(
            labelPos.X >= cardPos.X - 1 && labelPos.X < cardPos.X + card.Width,
            $"label X {labelPos.X:F0} outside card X [{cardPos.X:F0}..{cardPos.X + card.Width:F0}]\n{dump}");
    }

    private static (double X, double Y) AbsPosition(Avalonia.Controls.Control control)
    {
        double x = 0, y = 0;
        var current = control;
        while (current.Parent is Avalonia.Controls.Control parent)
        {
            x += Finite(Canvas.GetLeft(current));
            y += Finite(Canvas.GetTop(current));
            current = parent;
        }

        return (x, y);
    }

    // Canvas.GetLeft returns NaN when never set — treat that as 0
    private static double Finite(double value) => double.IsNaN(value) ? 0 : value;

    private static IEnumerable<Avalonia.Controls.Control> Ancestors(
        Avalonia.Controls.Control control)
    {
        var current = control;
        while (current.Parent is Avalonia.Controls.Control parent)
        {
            yield return parent;
            current = parent;
        }
    }

    private static TextBlock? FindText(Avalonia.Controls.Control root, string text)
    {
        if (root is TextBlock { Text: var value } tb && value == text)
        {
            return tb;
        }

        foreach (var child in root.GetVisualChildren().OfType<Avalonia.Controls.Control>())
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
