using Avalonia;
using Avalonia.Controls;
using Mochi.UI.HotReload;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.Themes.Fluent;
using Avalonia.VisualTree;
using System.Globalization;
using AControls = global::Avalonia.Controls;
using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Runtime;
using MochiButton = Mochi.UI.Controls.Button;

namespace Mochi.UI.Hosting.Avalonia;

public static class MochiApplication
{
    public static IMochiApplicationHost? Current { get; internal set; }

    public static MochiApplicationBuilder Create() => new();

    public static void Run<TComponent>() where TComponent : Component, new()
        => Run<TComponent>(ThemeData.Default, new WindowOptions());

    internal static void Run<TComponent>(
        ThemeData theme,
        WindowOptions windowOptions)
        where TComponent : Component, new()
    {
        BuildAvaloniaApp<TComponent>(theme, windowOptions)
            .StartWithClassicDesktopLifetime([]);
    }

    private static AppBuilder BuildAvaloniaApp<TComponent>(
        ThemeData theme,
        WindowOptions windowOptions)
        where TComponent : Component, new()
        => AppBuilder.Configure(() => new AvaloniaApp<TComponent>(
                theme,
                windowOptions))
            .UsePlatformDetect()
            .LogToTrace();
}

public interface IMochiApplicationHost
{
    void Reload();
    void Exit();
    void Restart();
    void Minimize();
    void Restore();
    void Activate();
}

public sealed class MochiApplicationBuilder
{
    private readonly WindowOptions _windowOptions = new();
    private readonly List<string> _fonts = [];

    public MochiApplicationBuilder UseTheme(ThemeData theme)
    {
        if (theme is null) throw new ArgumentNullException(nameof(theme));
        ThemeManager.Current.SetMode(theme.IsDark ? ThemeMode.Dark : ThemeMode.Light);
        return this;
    }

    /// <summary>
    /// Enables light, dark, or OS-following theme with live runtime updates.
    /// Change <c>ThemeManager.Current.Mode</c> anywhere to switch without restart.
    /// </summary>
    public MochiApplicationBuilder UseTheme(ThemeMode mode)
    {
        ThemeManager.Current.SetMode(mode);
        return this;
    }

    public MochiApplicationBuilder UseDesignSystem(DesignSystem system)
    {
        DesignManager.Current.System = system;
        return this;
    }

    public MochiApplicationBuilder UseCulture(CultureInfo culture)
    {
        CultureManager.Current.SetCulture(culture);
        return this;
    }

    public MochiApplicationBuilder UseWindow(Action<WindowOptions> configure)
    {
        configure(_windowOptions);
        return this;
    }

    /// <summary>Registers an application font from an asset path.</summary>
    public MochiApplicationBuilder UseFont(string assetPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(assetPath);
        _fonts.Add(assetPath);
        return this;
    }

    public void Run<TComponent>() where TComponent : Component, new()
    {
        ConfigureAssetResolver();
        foreach (var font in _fonts)
        {
            ApplicationAssets.RegisterFont(font);
        }

        MochiApplication.Run<TComponent>(ThemeManager.Current.Resolved, _windowOptions);
    }

    private static void ConfigureAssetResolver()
    {
        var baseDirectory = AppContext.BaseDirectory;
        AssetResolver.Configure(assetPath =>
        {
            var candidate = Path.GetFullPath(Path.Combine(baseDirectory, assetPath));
            if (!candidate.StartsWith(
                    Path.GetFullPath(baseDirectory) + Path.DirectorySeparatorChar,
                    StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            return File.Exists(candidate) ? candidate : assetPath;
        });
    }
}

internal static class ApplicationAssets
{
    public static void RegisterFont(string assetPath)
    {
        var path = AssetResolver.Resolve(assetPath);
        if (path is null || !File.Exists(path))
        {
            return;
        }

        try
        {
            var uri = new Uri(path);
            var collection = new ApplicationFontCollection(uri);
            if (collection.TryAddFontSource(new Uri(path)))
            {
                global::Avalonia.Media.FontManager.Current.AddFontCollection(collection);
            }
        }
        catch (Exception)
        {
            // A missing or invalid font must not prevent the app from starting.
        }
    }
}

internal sealed class ApplicationFontCollection(Uri key) :
    global::Avalonia.Media.Fonts.FontCollectionBase
{
    public override Uri Key { get; } = key;
}

internal sealed class AvaloniaApp<TComponent> : Application
    , IMochiApplicationHost
    where TComponent : Component, new()
{
    private TComponent _component = null!;
    private AControls.Window _window = null!;
    private readonly ElementTree _elementTree = new();
    private readonly AvaloniaRenderer _renderer;
    private readonly UpdateScheduler _scheduler =
        new(action => Dispatcher.UIThread.Post(action));

    private readonly WindowOptions _windowOptions;

    private readonly HotReloadServer? _hotReloadServer;

    public AvaloniaApp(ThemeData theme, WindowOptions windowOptions)
    {
        MochiApplication.Current = this;
        _renderer = new AvaloniaRenderer(theme);
        _windowOptions = windowOptions;
        ThemeManager.Current.SystemThemeProvider =
            () => ActualThemeVariant == ThemeVariant.Dark;
        ThemeManager.Current.RefreshSystemPreference();
        ApplyRequestedThemeVariant(ThemeManager.Current.Resolved);
        Styles.Add(new FluentTheme(null!));

        // Start hot reload server if enabled via environment variable
        if (Environment.GetEnvironmentVariable("MOCHI_HOT_RELOAD") == "1")
        {
            var port = int.TryParse(
                Environment.GetEnvironmentVariable("MOCHI_HOT_RELOAD_PORT"),
                out var configuredPort)
                ? configuredPort
                : 5173;
            _hotReloadServer = new HotReloadServer(port, () =>
            {
                Dispatcher.UIThread.Post(() =>
                {
                    MochiApplication.Current?.Reload();
                });
            });
            _hotReloadServer.Start();
            Component.EnableStatePersistence();
            Console.WriteLine($"[Mochi] Hot reload server listening on http://localhost:5173");
        }
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is not AControls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
        {
            return;
        }

        _component = new TComponent();
        _component.Invalidated += ScheduleRebuild;
        _component.Mount();
        _elementTree.SubtreeInvalidated += ScheduleRebuild;
        ThemeManager.Current.Changed += OnThemeChanged;
        DesignManager.Current.Changed += OnDesignChanged;
        CultureManager.Current.Changed += OnCultureChanged;
        ActualThemeVariantChanged += (_, _) =>
            ThemeManager.Current.RefreshSystemPreference();
        _elementTree.Mount(_component.Rebuild());
        _window = new AControls.Window
        {
            Title = _windowOptions.Title,
            Width = _windowOptions.Width,
            Height = _windowOptions.Height,
            MinWidth = _windowOptions.MinWidth,
            MinHeight = _windowOptions.MinHeight,
            CanResize = _windowOptions.CanResize,
            CanMaximize = _windowOptions.CanMaximize,
            CanMinimize = _windowOptions.CanMinimize,
            Background = ToBrush(_renderer.Theme.Background),
            Content = _renderer.Render(
                _elementTree.Root!,
                new Mochi.UI.Core.Size(480, 320))
        };
        _window.Closed += (_, _) =>
        {
            ThemeManager.Current.Changed -= OnThemeChanged;
            DesignManager.Current.Changed -= OnDesignChanged;
            CultureManager.Current.Changed -= OnCultureChanged;
            _hotReloadServer?.Stop();
            _elementTree.Unmount();
            _component.Unmount();
            MochiApplication.Current = null;
        };
        _window.SizeChanged += (_, _) => ScheduleRebuild();
        _window.KeyDown += (_, args) =>
        {
            if (args.Key == Key.Escape &&
                TryCloseTopOverlay(_elementTree.Root?.Widget))
            {
                args.Handled = true;
                return;
            }

            if (args.Key == Key.Tab)
            {
                var shift = args.KeyModifiers.HasFlag(KeyModifiers.Shift);
                var focused = shift
                    ? _renderer.FocusManager.FocusPrevious()
                    : _renderer.FocusManager.FocusNext();

                if (focused is not null)
                {
                    args.Handled = true;
                }
            }
        };
        desktop.MainWindow = _window;
        _window.Show();
        _window.Activate();
    }

    private void OnThemeChanged(ThemeData theme)
    {
        Dispatcher.UIThread.Post(() =>
        {
            ApplyRequestedThemeVariant(theme);
            if (_window is not null)
            {
                _window.Background = ToBrush(DesignManager.Current.Resolved.Background);
            }

            ScheduleRebuild();
        });
    }

    private void OnDesignChanged(DesignSystem _)
    {
        Dispatcher.UIThread.Post(() =>
        {
            ApplyRequestedThemeVariant(DesignManager.Current.Resolved);
            ScheduleRebuild();
        });
    }

    private void OnCultureChanged(CultureInfo _)
    {
        Dispatcher.UIThread.Post(Reload);
    }

    private void ApplyRequestedThemeVariant(ThemeData theme)
    {
        RequestedThemeVariant = ThemeManager.Current.Mode == ThemeMode.System
            ? ThemeVariant.Default
            : theme.IsDark ? ThemeVariant.Dark : ThemeVariant.Light;
    }

    private static SolidColorBrush ToBrush(UiColor color) =>
        new(Color.FromArgb(color.Alpha, color.Red, color.Green, color.Blue));

    private void ScheduleRebuild() => _scheduler.Schedule(Rebuild);

    private static bool TryCloseTopOverlay(Widget? widget)
    {
        if (widget is null)
        {
            return false;
        }

        var children = widget.GetChildren();
        for (var index = children.Count - 1; index >= 0; index--)
        {
            if (TryCloseTopOverlay(children[index]))
            {
                return true;
            }
        }

        switch (widget)
        {
            case BottomSheet { IsOpen: true } sheet when sheet.OnClose is not null:
                sheet.OnClose();
                return true;
            case Dialog { IsOpen: true } dialog when dialog.OnClose is not null:
                dialog.OnClose();
                return true;
            case Drawer { IsOpen: true } drawer when drawer.OnClose is not null:
                drawer.OnClose();
                return true;
            default:
                return false;
        }
    }

    private void Rebuild()
    {
        if (_component.IsMounted)
        {
            _elementTree.Update(_component.Rebuild());
            _window.Content = _renderer.Render(
                _elementTree.Root!,
                new Mochi.UI.Core.Size(_window.Width, _window.Height));
            if (_window.Content is AControls.Control root)
            {
                root.InvalidateMeasure();
                root.InvalidateArrange();
                root.InvalidateVisual();
            }
            DebugLayoutIfRequested((AControls.Control)_window.Content!);
        }
    }

    public void Reload() => Dispatcher.UIThread.Post(ScheduleRebuild);

    public void Exit() => Dispatcher.UIThread.Post(() =>
    {
        _component.Destroy();
        _window.Close();
    });

    public void Restart()
    {
        Reload();
    }

    public void Minimize() => Dispatcher.UIThread.Post(() =>
        _window.WindowState = WindowState.Minimized);

    public void Restore() => Dispatcher.UIThread.Post(() =>
        _window.WindowState = WindowState.Normal);

    public void Activate() => Dispatcher.UIThread.Post(() =>
    {
        _window.Show();
        _window.Activate();
    });

    /// <summary>
    /// Dumps the native control tree (positions/sizes) when the
    /// MOCHI_DEBUG_LAYOUT=1 environment variable is set.
    /// </summary>
    private static void DebugLayoutIfRequested(AControls.Control root)
    {
        if (Environment.GetEnvironmentVariable("MOCHI_DEBUG_LAYOUT") != "1")
        {
            return;
        }

        Console.WriteLine("[Mochi] --- native control tree ---");
        DumpControl(root, "  ");
    }

    private static void DumpControl(AControls.Control control, string indent)
    {
        var position = control.Parent is AControls.Panel
            ? $"pos=({AControls.Canvas.GetLeft(control)},{AControls.Canvas.GetTop(control)}) "
            : "";
        var text = control is AControls.TextBlock textBlock ? $" text='{textBlock.Text}'" : "";
        Console.WriteLine(
            $"{indent}{control.GetType().Name} {position}{control.Width}x{control.Height}{text}");

        foreach (var child in control.GetVisualChildren().OfType<AControls.Control>())
        {
            DumpControl(child, indent + "  ");
        }
    }

    private static AControls.Control Render(Widget widget)
    {
        AControls.Control control = widget switch
        {
            Text text => new AControls.TextBlock
            {
                Text = text.Value,
                FontSize = text.FontSize
            },
            Column column => CreateStackPanel(Orientation.Vertical, column.Children),
            Row row => CreateStackPanel(Orientation.Horizontal, row.Children),
            Box box => CreatePanel(box.Children),
            Stack stack => CreatePanel(stack.Children),
            Spacer spacer => new AControls.Border
            {
                Width = spacer.Width > 0 ? spacer.Width : double.NaN,
                Height = spacer.Height > 0 ? spacer.Height : double.NaN
            },
            MochiButton button => new AControls.Button
            {
                Content = button.Label,
                Padding = new Thickness(18, 8)
            }.Also(control => control.Click += (_, _) => button.OnClick()),
            _ => throw new NotSupportedException($"Widget '{widget.GetType().Name}' is not supported.")
        };

        return ApplyModifier(control, widget.Layout);
    }

    private static AControls.StackPanel CreateStackPanel(
        Orientation orientation,
        IReadOnlyList<Widget> children)
    {
        var panel = new AControls.StackPanel
        {
            Orientation = orientation,
            Spacing = 12
        };

        foreach (var child in children)
        {
            panel.Children.Add(Render(child));
        }

        return panel;
    }

    private static AControls.Panel CreatePanel(IReadOnlyList<Widget> children)
    {
        var panel = new AControls.Panel();

        foreach (var child in children)
        {
            panel.Children.Add(Render(child));
        }

        return panel;
    }

    private static AControls.Control ApplyModifier(AControls.Control control, Modifier modifier)
    {
        control.HorizontalAlignment = ToHorizontalAlignment(modifier.HorizontalAlignment);
        control.VerticalAlignment = ToVerticalAlignment(modifier.VerticalAlignment);

        if (modifier.FillMaxWidth)
        {
            control.HorizontalAlignment = HorizontalAlignment.Stretch;
        }

        if (modifier.FillMaxHeight)
        {
            control.VerticalAlignment = VerticalAlignment.Stretch;
        }

        var padding = modifier.Insets;
        if (padding is { Left: 0, Top: 0, Right: 0, Bottom: 0 })
        {
            return control;
        }

        return new AControls.Border
        {
            Padding = new Thickness(padding.Left, padding.Top, padding.Right, padding.Bottom),
            Child = control,
            HorizontalAlignment = control.HorizontalAlignment,
            VerticalAlignment = control.VerticalAlignment
        };
    }

    private static HorizontalAlignment ToHorizontalAlignment(LayoutAlignment alignment) =>
        alignment switch
        {
            LayoutAlignment.Center => HorizontalAlignment.Center,
            LayoutAlignment.End => HorizontalAlignment.Right,
            LayoutAlignment.Stretch => HorizontalAlignment.Stretch,
            _ => HorizontalAlignment.Left
        };

    private static VerticalAlignment ToVerticalAlignment(LayoutAlignment alignment) =>
        alignment switch
        {
            LayoutAlignment.Center => VerticalAlignment.Center,
            LayoutAlignment.End => VerticalAlignment.Bottom,
            LayoutAlignment.Stretch => VerticalAlignment.Stretch,
            _ => VerticalAlignment.Top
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
