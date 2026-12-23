namespace Mochi.UI.Core;

public enum ThemeMode
{
    Light,
    Dark,
    System
}

/// <summary>
/// Reactive theme state shared by the application shell and pages.
/// Change <see cref="Mode"/> from anywhere (e.g. a Settings switch) and the
/// host re-renders the whole tree — no per-page subscriptions required.
/// </summary>
public sealed class ThemeManager
{
    public static ThemeManager Current { get; } = new();

    private ThemeMode _mode = ThemeMode.Light;
    private bool _systemIsDark;

    /// <summary>Raised whenever the resolved theme changes.</summary>
    public event Action<ThemeData>? Changed;

    public ThemeMode Mode
    {
        get => _mode;
        set => SetMode(value);
    }

    /// <summary>Current resolved theme tokens.</summary>
    public ThemeData Resolved => Resolve(_mode);

    public bool IsDark => Resolved.IsDark;

    /// <summary>
    /// Hosts may supply a live OS preference provider. In System mode the
    /// manager resolves light or dark from it.
    /// </summary>
    public Func<bool>? SystemThemeProvider { get; set; }

    public void SetMode(ThemeMode mode)
    {
        if (_mode == mode)
        {
            return;
        }

        var previous = Resolved;
        _mode = mode;
        var next = Resolved;
        if (previous.IsDark != next.IsDark)
        {
            Changed?.Invoke(next);
        }
    }

    /// <summary>Updates the OS preference; affects System mode only.</summary>
    public void SetSystemThemeIsDark(bool isDark)
    {
        var previous = Resolved;
        _systemIsDark = isDark;
        if (_mode != ThemeMode.System)
        {
            return;
        }

        var next = Resolve(_mode);
        if (previous.IsDark != next.IsDark)
        {
            Changed?.Invoke(next);
        }
    }

    /// <summary>Synchronizes with the host's OS preference provider.</summary>
    public void RefreshSystemPreference()
    {
        if (SystemThemeProvider is { } provider)
        {
            SetSystemThemeIsDark(provider());
        }
    }

    private ThemeData Resolve(ThemeMode mode) => mode switch
    {
        ThemeMode.Dark => ThemeData.Dark,
        ThemeMode.System => _systemIsDark ? ThemeData.Dark : ThemeData.Light,
        _ => ThemeData.Light
    };
}
