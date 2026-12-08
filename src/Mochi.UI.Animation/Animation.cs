namespace Mochi.UI.Animation;

/// <summary>
/// A generic animation that interpolates between two values.
/// </summary>
/// <typeparam name="T">The value type to animate.</typeparam>
public sealed class Animation<T>
{
    private readonly Func<T, T, double, T> _interpolate;

    /// <summary>The start value.</summary>
    public T From { get; }

    /// <summary>The end value.</summary>
    public T To { get; }

    /// <summary>The current interpolated value.</summary>
    public T Current { get; private set; }

    /// <summary>The animation duration.</summary>
    public TimeSpan Duration { get; }

    /// <summary>The easing function.</summary>
    public Func<double, double> Easing { get; }

    /// <summary>
    /// Creates an animation between two values.
    /// </summary>
    /// <param name="from">Start value.</param>
    /// <param name="to">End value.</param>
    /// <param name="duration">Animation duration.</param>
    /// <param name="easing">Easing function. Default is linear.</param>
    /// <param name="interpolate">Interpolation function for type T.</param>
    public Animation(
        T from,
        T to,
        TimeSpan duration,
        Func<double, double>? easing = null,
        Func<T, T, double, T>? interpolate = null)
    {
        From = from;
        To = to;
        Duration = duration;
        Easing = easing ?? Mochi.UI.Animation.Easing.Linear;
        Current = from;
        _interpolate = interpolate ?? DefaultInterpolate;
    }

    /// <summary>
    /// Gets the interpolated value at the given progress.
    /// </summary>
    /// <param name="progress">Progress from 0 to 1.</param>
    public T ValueAt(double progress)
    {
        var eased = Easing(progress);
        return _interpolate(From, To, eased);
    }

    /// <summary>
    /// Updates the current value based on elapsed time.
    /// </summary>
    /// <param name="elapsed">Elapsed time since animation start.</param>
    public void Update(TimeSpan elapsed)
    {
        var progress = Math.Min(1, elapsed.TotalMilliseconds / Duration.TotalMilliseconds);
        Current = ValueAt(progress);
    }

    private static T DefaultInterpolate(T from, T to, double t) =>
        t <= 0 ? from : t >= 1 ? to : to;
}

/// <summary>
/// Provides interpolation functions for common numeric types.
/// </summary>
public static class Interpolation
{
    /// <summary>Linear interpolation between two doubles.</summary>
    public static double Lerp(double from, double to, double t) =>
        from + (to - from) * t;

    /// <summary>Linear interpolation between two floats.</summary>
    public static float Lerp(float from, float to, float t) =>
        from + (to - from) * t;

    /// <summary>Linear interpolation between two ints.</summary>
    public static int Lerp(int from, int to, double t) =>
        (int)(from + (to - from) * t);
}
