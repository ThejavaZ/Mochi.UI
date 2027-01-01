namespace Mochi.UI.Core;

public enum SurfaceChrome { Flat, Elevated, Beveled, Glass, Gradient }
public enum ButtonChrome { Filled, Tonal, Outlined, Ghost, RaisedBevel, Glossy }
public enum InputDecoration { Outlined, Filled, Underline, Beveled, Terminal }
public enum NavigationIndicator { Pill, Underline, RailBar, ClassicTab, None }

public sealed record DesignTokens
{
    public double RadiusSmall { get; init; } = 6;
    public double RadiusMedium { get; init; } = 10;
    public double RadiusLarge { get; init; } = 16;
    public double ControlHeight { get; init; } = 40;
    public double SpacingUnit { get; init; } = 8;
    public double BorderThickness { get; init; } = 1;
    public SurfaceChrome SurfaceChrome { get; init; } = SurfaceChrome.Flat;
    public ButtonChrome ButtonChrome { get; init; } = ButtonChrome.Filled;
    public InputDecoration InputDecoration { get; init; } = InputDecoration.Outlined;
    public NavigationIndicator NavigationIndicator { get; init; } = NavigationIndicator.Pill;
    public string FontFamily { get; init; } = "Inter";
}

public sealed record DesignSystem(
    string Name,
    ThemeData Light,
    ThemeData Dark,
    DesignTokens Tokens);

public static class DesignSystems
{
    private static readonly Dictionary<string, DesignSystem> Registered =
        new(StringComparer.OrdinalIgnoreCase);

    public static DesignSystem Fluent { get; } = Register(CreateFluent());
    public static DesignSystem Material3 { get; } = Register(CreateMaterial3());
    public static DesignSystem Cupertino { get; } = Register(CreateCupertino());
    public static DesignSystem Classic95 { get; } = Register(CreateClassic95());
    public static DesignSystem ClassicXP { get; } = Register(CreateClassicXP());
    public static DesignSystem Aero { get; } = Register(CreateAero());
    public static DesignSystem RetroMono { get; } = Register(CreateRetroMono());

    public static IReadOnlyCollection<DesignSystem> All => Registered.Values;

    public static DesignSystem Register(DesignSystem system)
    {
        Registered[system.Name] = system;
        return system;
    }

    public static DesignSystem Get(string name) =>
        Registered.TryGetValue(name, out var system)
            ? system
            : throw new KeyNotFoundException($"Design system '{name}' is not registered.");

    private static DesignSystem CreateFluent() => new(
        "fluent",
        ThemeData.Light,
        ThemeData.Dark,
        new() { RadiusMedium = 8, RadiusLarge = 12 });

    private static DesignSystem CreateMaterial3() => new(
        "material3",
        ThemeData.Light with { Primary = new(103, 80, 164), Border = new(190, 185, 200) },
        ThemeData.Dark with { Primary = new(210, 180, 255), Border = new(90, 82, 105) },
        new() { RadiusMedium = 12, RadiusLarge = 20, ButtonChrome = ButtonChrome.Tonal });

    private static DesignSystem CreateCupertino() => new(
        "cupertino",
        ThemeData.Light with { Primary = new(0, 122, 255), Border = new(210, 210, 215) },
        ThemeData.Dark with { Primary = new(10, 132, 255), Border = new(70, 70, 75) },
        new() { RadiusMedium = 10, RadiusLarge = 14, SpacingUnit = 10 });

    private static DesignSystem CreateClassic95() => new(
        "classic95",
        new ThemeData
        {
            Primary = new(0, 0, 128), Surface = new(192, 192, 192),
            Background = new(192, 192, 192), Text = new(0, 0, 0),
            MutedText = new(32, 32, 32), Border = new(128, 128, 128)
        },
        new ThemeData
        {
            IsDark = true, Primary = new(0, 0, 128), Surface = new(64, 64, 64),
            Background = new(32, 32, 32), Text = new(255, 255, 255),
            MutedText = new(210, 210, 210), Border = new(192, 192, 192)
        },
        new() { RadiusSmall = 0, RadiusMedium = 0, RadiusLarge = 0, BorderThickness = 2,
            ButtonChrome = ButtonChrome.RaisedBevel, InputDecoration = InputDecoration.Beveled,
            NavigationIndicator = NavigationIndicator.ClassicTab, FontFamily = "Tahoma" });

    private static DesignSystem CreateClassicXP() => new(
        "classicxp",
        ThemeData.Light with { Primary = new(45, 110, 210), Surface = new(235, 240, 250) },
        ThemeData.Dark with { Primary = new(70, 130, 220) },
        new() { RadiusMedium = 8, RadiusLarge = 12, ButtonChrome = ButtonChrome.Glossy });

    private static DesignSystem CreateAero() => new(
        "aero", ThemeData.Light, ThemeData.Dark,
        new() { RadiusMedium = 8, RadiusLarge = 14, SurfaceChrome = SurfaceChrome.Glass });

    private static DesignSystem CreateRetroMono() => new(
        "retromono",
        new ThemeData
        {
            Primary = new(0, 190, 0), Surface = new(0, 0, 0),
            Background = new(0, 0, 0), Text = new(0, 255, 0),
            MutedText = new(0, 180, 0), Border = new(0, 150, 0)
        },
        new ThemeData
        {
            IsDark = true, Primary = new(255, 176, 0), Surface = new(0, 0, 0),
            Background = new(0, 0, 0), Text = new(255, 176, 0),
            MutedText = new(210, 140, 0), Border = new(180, 120, 0)
        },
        new() { RadiusSmall = 0, RadiusMedium = 0, RadiusLarge = 0,
            InputDecoration = InputDecoration.Terminal, NavigationIndicator = NavigationIndicator.None,
            FontFamily = "Consolas" });
}

public sealed class DesignManager
{
    public static DesignManager Current { get; } = new();
    private DesignSystem _system = DesignSystems.Fluent;

    public event Action<DesignSystem>? Changed;
    public DesignSystem System
    {
        get => _system;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            if (ReferenceEquals(_system, value)) return;
            _system = value;
            Changed?.Invoke(value);
        }
    }

    public ThemeData Resolved =>
        ThemeManager.Current.IsDark ? _system.Dark : _system.Light;
    public DesignTokens Tokens => _system.Tokens;
}
