namespace Mochi.UI.Animation;

/// <summary>
/// Animation presets for common effects.
/// </summary>
public static class AnimationPresets
{
    /// <summary>Fade in animation.</summary>
    public static Animation<double> FadeIn(TimeSpan? duration = null) =>
        new(0, 1, duration ?? TimeSpan.FromMilliseconds(300), Easing.EaseOut);

    /// <summary>Fade out animation.</summary>
    public static Animation<double> FadeOut(TimeSpan? duration = null) =>
        new(1, 0, duration ?? TimeSpan.FromMilliseconds(300), Easing.EaseIn);

    /// <summary>Slide in from left.</summary>
    public static Animation<double> SlideInLeft(TimeSpan? duration = null) =>
        new(-100, 0, duration ?? TimeSpan.FromMilliseconds(300), Easing.EaseOut);

    /// <summary>Slide in from right.</summary>
    public static Animation<double> SlideInRight(TimeSpan? duration = null) =>
        new(100, 0, duration ?? TimeSpan.FromMilliseconds(300), Easing.EaseOut);

    /// <summary>Slide in from bottom.</summary>
    public static Animation<double> SlideInUp(TimeSpan? duration = null) =>
        new(100, 0, duration ?? TimeSpan.FromMilliseconds(300), Easing.EaseOut);

    /// <summary>Scale in animation.</summary>
    public static Animation<double> ScaleIn(TimeSpan? duration = null) =>
        new(0.8, 1, duration ?? TimeSpan.FromMilliseconds(300), Easing.EaseOutBack);

    /// <summary>Scale out animation.</summary>
    public static Animation<double> ScaleOut(TimeSpan? duration = null) =>
        new(1, 0.8, duration ?? TimeSpan.FromMilliseconds(300), Easing.EaseIn);

    /// <summary>Bounce animation.</summary>
    public static Animation<double> Bounce(TimeSpan? duration = null) =>
        new(0, 1, duration ?? TimeSpan.FromMilliseconds(600), Easing.EaseOutBounce);
}
