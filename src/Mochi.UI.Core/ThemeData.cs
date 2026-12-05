namespace Mochi.UI.Core;

public readonly record struct UiColor(
    byte Red,
    byte Green,
    byte Blue,
    byte Alpha = 255);

public sealed record ThemeData
{
    public static ThemeData Default { get; } = new();

    public UiColor Primary { get; init; } = new(45, 93, 171);
    public UiColor Surface { get; init; } = new(255, 255, 255);
    public UiColor Background { get; init; } = new(245, 247, 250);
    public UiColor Text { get; init; } = new(28, 31, 36);
    public UiColor MutedText { get; init; } = new(95, 102, 112);
    public UiColor Border { get; init; } = new(190, 197, 208);
    public UiColor Error { get; init; } = new(180, 45, 45);
    public UiColor Success { get; init; } = new(35, 125, 75);
}
