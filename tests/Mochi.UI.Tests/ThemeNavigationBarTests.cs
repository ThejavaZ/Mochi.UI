using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.VisualTree;
using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Widgets;

namespace Mochi.UI.Tests;

/// <summary>
/// Guards reactive theme updates (ADR-0007) on cached native controls such as
/// the bottom navigation bar and app bar.
/// </summary>
[Collection("ThemeManager")]
public sealed class ThemeNavigationBarTests : IDisposable
{
    private readonly ThemeMode _original = ThemeManager.Current.Mode;

    public void Dispose() => ThemeManager.Current.Mode = _original;

    [Fact]
    public void navigation_bar_and_app_bar_follow_runtime_theme_switch()
    {
        ThemeManager.Current.Mode = ThemeMode.Light;
        var renderer = new AvaloniaRenderer(ThemeManager.Current.Resolved);
        var tree = new ElementTree();
        var root = Scaffold(
            topBar: AppBar("Title"),
            body: Text("Body"),
            bottomBar: NavigationBar(0, null, "Counter", "Settings"));
        tree.Mount(root);

        var native = renderer.Render(tree.Root!, new Mochi.UI.Core.Size(480, 680));
        var (appBarBrush, navBarBrush) = FindBarBrushes(native);
        Assert.Equal(
            Color.FromRgb(45, 93, 171),
            ((ISolidColorBrush)appBarBrush!).Color);
        Assert.Equal(Colors.White, ((ISolidColorBrush)navBarBrush!).Color);

        ThemeManager.Current.Mode = ThemeMode.Dark;
        tree.Update(root);
        renderer.Render(tree.Root!, new Mochi.UI.Core.Size(480, 680));

        (appBarBrush, navBarBrush) = FindBarBrushes(native);
        Assert.Equal(
            Color.FromRgb(111, 168, 255),
            ((ISolidColorBrush)appBarBrush!).Color);
        Assert.Equal(
            Color.FromRgb(36, 39, 45),
            ((ISolidColorBrush)navBarBrush!).Color);

        var selected = FindNavPills(native)
            .First(p => p.GetVisualDescendants().OfType<TextBlock>()
                .Any(t => t.Text == "Counter"));
        Assert.Equal(
            Color.FromRgb(111, 168, 255),
            ((ISolidColorBrush)selected.Background!).Color);
    }

    private static List<Avalonia.Controls.Border> FindNavPills(
        Avalonia.Controls.Control root)
    {
        var list = new List<Avalonia.Controls.Border>();
        void Walk(Avalonia.Controls.Control c)
        {
            if (c is Avalonia.Controls.Border { CornerRadius: { TopLeft: 12 } } b)
            {
                list.Add(b);
            }

            foreach (var ch in c.GetVisualChildren().OfType<Avalonia.Controls.Control>()) Walk(ch);
        }
        Walk(root);
        return list;
    }

    private static (IBrush? AppBar, IBrush? NavBar) FindBarBrushes(
        Avalonia.Controls.Control root)
    {
        IBrush? appBar = null;
        IBrush? navBar = null;

        void Walk(Avalonia.Controls.Control control)
        {
            if (control is Avalonia.Controls.Border bar &&
                bar.Child is DockPanel appBarDock &&
                appBarDock.Children.OfType<TextBlock>().Any(t => t.Text == "Title"))
            {
                appBar = bar.Background;
            }
            else if (control is Avalonia.Controls.StackPanel barPanel &&
                     barPanel.Children.OfType<Avalonia.Controls.Border>()
                         .Any(p => p.GetVisualDescendants().OfType<TextBlock>()
                             .Any(t => t.Text == "Counter")))
            {
                navBar = barPanel.Background;
            }

            foreach (var child in control.GetVisualChildren().OfType<Avalonia.Controls.Control>())
            {
                Walk(child);
            }
        }

        Walk(root);
        return (appBar, navBar);
    }
}
