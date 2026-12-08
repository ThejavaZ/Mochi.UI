namespace Mochi.UI.Animation;

/// <summary>
/// Easing functions for animation timing.
/// </summary>
public static class Easing
{
    /// <summary>Linear interpolation.</summary>
    public static double Linear(double t) => t;

    /// <summary>Accelerates from start.</summary>
    public static double EaseIn(double t) => t * t;

    /// <summary>Decelerates to end.</summary>
    public static double EaseOut(double t) => 1 - (1 - t) * (1 - t);

    /// <summary>Accelerates then decelerates.</summary>
    public static double EaseInOut(double t) =>
        t < 0.5 ? 2 * t * t : 1 - Math.Pow(-2 * t + 2, 2) / 2;

    /// <summary>Overshoots then settles.</summary>
    public static double EaseOutBack(double t)
    {
        const double c1 = 1.70158;
        const double c3 = c1 + 1;
        return 1 + c3 * Math.Pow(t - 1, 3) + c1 * Math.Pow(t - 1, 2);
    }

    /// <summary>Bouncy overshoot.</summary>
    public static double EaseOutBounce(double t)
    {
        const double n1 = 7.5625;
        const double d1 = 2.75;

        if (t < 1 / d1)
        {
            return n1 * t * t;
        }
        else if (t < 2 / d1)
        {
            t -= 1.5 / d1;
            return n1 * t * t + 0.75;
        }
        else if (t < 2.5 / d1)
        {
            t -= 2.25 / d1;
            return n1 * t * t + 0.9375;
        }
        else
        {
            t -= 2.625 / d1;
            return n1 * t * t + 0.984375;
        }
    }
}
