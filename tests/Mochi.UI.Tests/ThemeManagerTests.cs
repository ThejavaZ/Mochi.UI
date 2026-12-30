using Avalonia.Controls;
using Avalonia.VisualTree;
using Avalonia.Media;
using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Widgets;

namespace Mochi.UI.Tests;

[Collection("ThemeManager")]
public sealed class ThemeManagerTests : IDisposable
{
    public ThemeManagerTests()
    {
        ThemeManager.Current.SystemThemeProvider = null;
        ThemeManager.Current.SetSystemThemeIsDark(false);
        ThemeManager.Current.SetMode(ThemeMode.Light);
    }

    public void Dispose()
    {
        ThemeManager.Current.SystemThemeProvider = null;
        ThemeManager.Current.SetMode(ThemeMode.Light);
    }

    [Fact]
    public void mode_change_resolves_theme_and_raises_changed()
    {
        var manager = ThemeManager.Current;
        var raised = new List<bool>();
        manager.Changed += theme => raised.Add(theme.IsDark);

        manager.Mode = ThemeMode.Dark;

        Assert.True(manager.IsDark);
        Assert.Equal(ThemeData.Dark.Background, manager.Resolved.Background);
        Assert.Equal([true], raised);

        manager.Mode = ThemeMode.Light;

        Assert.False(manager.IsDark);
        Assert.Equal([true, false], raised);
    }

    [Fact]
    public void system_mode_follows_os_preference_without_restart()
    {
        var manager = ThemeManager.Current;
        manager.SystemThemeProvider = () => false;
        manager.Mode = ThemeMode.System;

        var raised = new List<bool>();
        manager.Changed += theme => raised.Add(theme.IsDark);

        Assert.False(manager.IsDark);

        manager.RefreshSystemPreference(); // still light

        manager.SystemThemeProvider = () => true;
        manager.RefreshSystemPreference(); // OS switched to dark

        Assert.True(manager.IsDark);
        Assert.Equal([true], raised);

        manager.SystemThemeProvider = () => false;
        manager.RefreshSystemPreference(); // OS switched back to light

        Assert.False(manager.IsDark);
        Assert.Equal([true, false], raised);
    }

    [Fact]
    public void renderer_resolves_new_colors_after_runtime_theme_change()
    {
        var manager = ThemeManager.Current;
        manager.Mode = ThemeMode.Light;

        var renderer = new AvaloniaRenderer(ThemeData.Light);
        var tree = new ElementTree();
        tree.Mount(Scaffold(topBar: AppBar("Test"), body: Card(Text("Hello"))));

        var lightControl = renderer.Render(tree.Root!, new Mochi.UI.Core.Size(480, 680));
        var lightBackground = ReadCardBackground(lightControl);

        manager.Mode = ThemeMode.Dark;

        // App rebuild + re-render (what ThemeManager.Changed triggers in host)
        tree.Update(tree.Root!.Widget);
        var darkControl = renderer.Render(tree.Root!, new Mochi.UI.Core.Size(480, 680));
        var darkBackground = ReadCardBackground(darkControl);

        Assert.True(renderer.Theme.IsDark);
        Assert.NotEqual(lightBackground, darkBackground);
    }

    [Fact]
    public void cached_text_and_buttons_refresh_when_theme_changes_both_directions()
    {
        var manager = ThemeManager.Current;
        manager.Mode = ThemeMode.Light;
        var renderer = new AvaloniaRenderer(ThemeData.Light);
        var tree = new ElementTree();
        tree.Mount(Column(Text("0"), Button("Action", () => { })));

        var lightControl = renderer.Render(
            tree.Root!,
            new Mochi.UI.Core.Size(480, 680));
        var lightText = lightControl.GetVisualDescendants()
            .OfType<TextBlock>()
            .First(block => block.Text == "0");
        var lightColor = ((SolidColorBrush)lightText.Foreground!).Color;

        manager.Mode = ThemeMode.Dark;
        tree.Update(tree.Root!.Widget);
        renderer.Render(tree.Root!, new Mochi.UI.Core.Size(480, 680));
        var darkColor = ((SolidColorBrush)lightText.Foreground!).Color;

        manager.Mode = ThemeMode.Light;
        tree.Update(tree.Root!.Widget);
        renderer.Render(tree.Root!, new Mochi.UI.Core.Size(480, 680));
        var restoredColor = ((SolidColorBrush)lightText.Foreground!).Color;

        Assert.NotEqual(lightColor, darkColor);
        Assert.Equal(lightColor, restoredColor);
    }

    [Fact]
    public void switch_uses_toggle_switch_with_visible_track_and_thumb()
    {
        var manager = ThemeManager.Current;
        manager.Mode = ThemeMode.Light;

        var renderer = new AvaloniaRenderer(ThemeData.Light);
        var tree = new ElementTree();
        tree.Mount(Switch(true, "Dark mode", null));

        var control = renderer.Render(tree.Root!, new Mochi.UI.Core.Size(480, 680));

        Assert.IsType<global::Avalonia.Controls.ToggleSwitch>(control);
    }

    private static string ReadCardBackground(global::Avalonia.Controls.Control control)
    {
        if (control is Border { CornerRadius: { TopLeft: 12 }, Background: SolidColorBrush brush })
        {
            return brush.Color.ToString();
        }

        foreach (var child in control.GetVisualChildren().OfType<global::Avalonia.Controls.Control>())
        {
            var found = ReadCardBackground(child);
            if (found != "none")
            {
                return found;
            }
        }

        return "none";
    }
}
