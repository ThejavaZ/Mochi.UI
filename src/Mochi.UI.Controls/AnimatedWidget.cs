using Mochi.UI.Animation;
using Mochi.UI.Core;

namespace Mochi.UI.Controls;

/// <summary>
/// Wraps a child widget with animatable opacity, translation, and scale.
/// </summary>
/// <param name="Child">The child widget to animate.</param>
/// <param name="Opacity">Current opacity from 0 to 1. Default is 1.</param>
/// <param name="TranslateX">Horizontal translation in pixels. Default is 0.</param>
/// <param name="TranslateY">Vertical translation in pixels. Default is 0.</param>
/// <param name="Scale">Scale factor. Default is 1.</param>
/// <example>
/// <code>
/// AnimatedWidget(
///     Text("Hello"),
///     Opacity: 0.5f,
///     TranslateX: -20)
/// </code>
/// </example>
public sealed record AnimatedWidget(
    Widget Child,
    double Opacity = 1.0,
    double TranslateX = 0,
    double TranslateY = 0,
    double Scale = 1.0) : Widget
{
    public override IReadOnlyList<Widget> GetChildren() => [Child];

    /// <summary>Creates a copy with the specified opacity.</summary>
    public AnimatedWidget WithOpacity(double opacity) =>
        this with { Opacity = opacity };

    /// <summary>Creates a copy with the specified translation.</summary>
    public AnimatedWidget WithTranslation(double x, double y) =>
        this with { TranslateX = x, TranslateY = y };

    /// <summary>Creates a copy with the specified scale.</summary>
    public AnimatedWidget WithScale(double scale) =>
        this with { Scale = scale };

    /// <summary>Creates a copy with fade-in animation state.</summary>
    public AnimatedWidget FadeIn(double progress) =>
        this with { Opacity = progress };

    /// <summary>Creates a copy with slide animation state.</summary>
    public AnimatedWidget Slide(double progress, double fromX = 100) =>
        this with { TranslateX = fromX * (1 - progress), Opacity = progress };

    /// <summary>Creates a copy with scale animation state.</summary>
    public AnimatedWidget Pop(double progress) =>
        this with { Scale = 0.8 + 0.2 * progress, Opacity = progress };
}

/// <summary>
/// Factory methods for animated widgets.
/// </summary>
public static class AnimatedWidgets
{
    /// <summary>Creates a fade-in animated widget.</summary>
    public static AnimatedWidget FadeIn(Widget child, double progress) =>
        new(child, Opacity: progress);

    /// <summary>Creates a slide-in animated widget.</summary>
    public static AnimatedWidget SlideIn(
        Widget child,
        double progress,
        double fromX = 100,
        double fromY = 0) =>
        new(child,
            Opacity: progress,
            TranslateX: fromX * (1 - progress),
            TranslateY: fromY * (1 - progress));

    /// <summary>Creates a scale-in animated widget.</summary>
    public static AnimatedWidget ScaleIn(Widget child, double progress) =>
        new(child,
            Opacity: progress,
            Scale: 0.8 + 0.2 * progress);
}
