namespace Mochi.UI.Core;

public readonly record struct Size(double Width, double Height)
{
    public static Size Zero => new(0, 0);
}

public readonly record struct Offset(double X, double Y)
{
    public static Offset Zero => new(0, 0);
}

public readonly record struct Rect(double X, double Y, double Width, double Height)
{
    public static Rect FromSize(Size size) => new(0, 0, size.Width, size.Height);

    public Size Size => new(Width, Height);
}

public readonly record struct Constraints
{
    public Constraints(
        double minWidth = 0,
        double maxWidth = double.PositiveInfinity,
        double minHeight = 0,
        double maxHeight = double.PositiveInfinity)
    {
        Validate(minWidth, maxWidth, nameof(minWidth), nameof(maxWidth));
        Validate(minHeight, maxHeight, nameof(minHeight), nameof(maxHeight));

        MinWidth = minWidth;
        MaxWidth = maxWidth;
        MinHeight = minHeight;
        MaxHeight = maxHeight;
    }

    public double MinWidth { get; }
    public double MaxWidth { get; }
    public double MinHeight { get; }
    public double MaxHeight { get; }

    public Size Smallest => new(MinWidth, MinHeight);
    public Size Biggest => new(MaxWidth, MaxHeight);

    public Size Constrain(Size size) =>
        new(
            Math.Clamp(size.Width, MinWidth, MaxWidth),
            Math.Clamp(size.Height, MinHeight, MaxHeight));

    public Constraints Tighten(Size? size = null)
    {
        var target = size ?? Biggest;
        var constrained = Constrain(target);
        return new Constraints(
            constrained.Width,
            constrained.Width,
            constrained.Height,
            constrained.Height);
    }

    private static void Validate(
        double minimum,
        double maximum,
        string minimumName,
        string maximumName)
    {
        if (double.IsNaN(minimum) || minimum < 0)
        {
            throw new ArgumentOutOfRangeException(minimumName);
        }

        if (double.IsNaN(maximum) || maximum < minimum)
        {
            throw new ArgumentOutOfRangeException(maximumName);
        }
    }
}
