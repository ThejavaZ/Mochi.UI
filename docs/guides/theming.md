# Theming

Mochi provides a token-based, **reactive** theming system with light, dark and
system modes. See [ADR-0007](../adr/0007-reactive-theme-management.md).

## Theme Modes

```csharp
MochiApplication.Create()
    .UseTheme(ThemeMode.Light)    // or ThemeMode.Dark / ThemeMode.System
    .Run<MainWindow>();
```

`ThemeMode.System` follows the OS preference **live** — no restart required.

### Runtime switching (one line)

`ThemeManager.Current` coordinates the whole tree. Change `Mode` from any page,
component or ViewModel; the host subscribes once and re-renders the entire UI
(AppBar, Cards, Buttons, Navigation, window background):

```csharp
ThemeManager.Current.Mode =
    isDark.Value ? ThemeMode.Dark : ThemeMode.Light;

// Follow the OS again:
ThemeManager.Current.Mode = ThemeMode.System;

// Current resolved tokens:
var isDark = ThemeManager.Current.IsDark;
var tokens = ThemeManager.Current.Resolved;
```

The generated Settings page uses exactly this API — no per-page subscriptions.

## Static Theme Override

`UseTheme(ThemeData)` is still available for a fixed startup theme:

```csharp
MochiApplication.Create()
    .UseTheme(ThemeData.Default)  // Light theme
    .Run<App>();

MochiApplication.Create()
    .UseTheme(ThemeData.Dark)     // Dark theme
    .Run<App>();
```

## Design Tokens

`ThemeData` defines the visual tokens used by all widgets:

```csharp
public sealed record ThemeData
{
    public bool IsDark { get; init; }
    public UiColor Primary { get; init; }
    public UiColor Surface { get; init; }
    public UiColor Background { get; init; }
    public UiColor Text { get; init; }
    public UiColor MutedText { get; init; }
    public UiColor Border { get; init; }
    public UiColor Error { get; init; }
    public UiColor Success { get; init; }
}
```

## Custom Themes

Create your own theme:

```csharp
var myTheme = new ThemeData
{
    IsDark = true,
    Primary = new UiColor(100, 200, 255),    // Sky blue
    Surface = new UiColor(30, 30, 40),        // Dark surface
    Background = new UiColor(20, 20, 30),     // Darker background
    Text = new UiColor(240, 240, 245),        // Light text
    MutedText = new UiColor(150, 150, 160),   // Muted text
    Border = new UiColor(60, 60, 70),         // Subtle border
    Error = new UiColor(255, 100, 100),       // Red error
    Success = new UiColor(100, 255, 150)      // Green success
};

MochiApplication.Create()
    .UseTheme(myTheme)
    .Run<App>();
```

## UiColor

Colors are defined as RGBA:

```csharp
new UiColor(red, green, blue)           // Opaque
new UiColor(red, green, blue, alpha)    // With transparency

// Examples
new UiColor(255, 0, 0)          // Red
new UiColor(0, 255, 0, 128)     // Semi-transparent green
new UiColor(45, 93, 171)        // Mochi primary blue
```

## Using Theme Tokens in Widgets

### Text Color

```csharp
Text("Error")
    .WithTextColor(ThemeData.Default.Error);

Text("Success")
    .WithTextColor(ThemeData.Default.Success);
```

### Button Variants

Buttons automatically use theme colors:

```csharp
// Primary uses theme.Primary
Button("Save", OnClick)

// Danger uses theme.Error
Button("Delete", OnClick).WithVariant(ButtonVariant.Danger)
```

### Custom Widget Colors

```csharp
Card(Text("Content"))
    .WithLayout(Modifier.Empty
        .Background(theme.Surface));
```

## Theme Detection

```csharp
public sealed class MyPage : Component
{
    public override Widget Build()
    {
        var isDark = ThemeManager.Current.IsDark;
        return Text(isDark ? "Dark mode" : "Light mode");
    }
}
```

## Theme Switching

Do **not** store the theme in local `UseState` — local state only rebuilds the
widget tree, not the host's theme tokens. Use `ThemeManager.Current.Mode`:

```csharp
Switch(
    ThemeManager.Current.IsDark,
    "",
    value => ThemeManager.Current.Mode =
        value ? ThemeMode.Dark : ThemeMode.Light);
```

`ThemeManager.Changed` is raised when the resolved theme changes; the host
updates `RequestedThemeVariant`, the window background and triggers a full
rebuild automatically.

## Best Practices

1. **Use theme tokens** instead of hardcoded colors
2. **Test both themes** — ensure contrast is readable
3. **Keep custom themes consistent** — use a color palette generator
4. **Use `MutedText`** for secondary content
5. **Use `Error` and `Success`** for status indicators
