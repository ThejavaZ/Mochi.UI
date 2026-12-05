using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Threading;
using AControls = global::Avalonia.Controls;
using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Runtime;
using MochiButton = Mochi.UI.Controls.Button;

namespace Mochi.UI.Hosting.Avalonia;

public static class MochiApplication
{
    public static void Run<TComponent>() where TComponent : Component, new()
    {
        BuildAvaloniaApp<TComponent>().StartWithClassicDesktopLifetime([]);
    }

    private static AppBuilder BuildAvaloniaApp<TComponent>() where TComponent : Component, new()
        => AppBuilder.Configure(() => new AvaloniaApp<TComponent>())
            .UsePlatformDetect()
            .LogToTrace();
}

internal sealed class AvaloniaApp<TComponent> : Application
    where TComponent : Component, new()
{
    private TComponent _component = null!;
    private AControls.Window _window = null!;

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is not AControls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
        {
            return;
        }

        _component = new TComponent();
        _component.Invalidated += Rebuild;
        _window = new AControls.Window
        {
            Title = "Mochi UI MVP",
            Width = 480,
            Height = 320,
            Content = Render(_component.Rebuild())
        };
        desktop.MainWindow = _window;
        _window.Show();
    }

    private void Rebuild()
    {
        Dispatcher.UIThread.Post(() => _window.Content = Render(_component.Rebuild()));
    }

    private static AControls.Control Render(Widget widget) => widget switch
    {
        Text text => new AControls.TextBlock
        {
            Text = text.Value,
            FontSize = text.FontSize,
            HorizontalAlignment = HorizontalAlignment.Center
        },
        Column column => new AControls.StackPanel
        {
            Orientation = Orientation.Vertical,
            Spacing = 12,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
        }.Also(panel =>
        {
            foreach (var child in column.Children)
            {
                panel.Children.Add(Render(child));
            }
        }),
        MochiButton button => new AControls.Button
        {
            Content = button.Label,
            HorizontalAlignment = HorizontalAlignment.Center,
            Padding = new Thickness(18, 8)
        }.Also(control => control.Click += (_, _) => button.OnClick()),
        _ => throw new NotSupportedException($"Widget '{widget.GetType().Name}' is not supported.")
    };
}

internal static class ControlExtensions
{
    public static T Also<T>(this T value, Action<T> action)
    {
        action(value);
        return value;
    }
}
