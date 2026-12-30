using Mochi.UI.Core;
using Mochi.UI.Runtime;

namespace Mochi.UI.Animation;

/// <summary>
/// Extension methods for animating values in components.
/// </summary>
public static class AnimationHooks
{
    /// <summary>
    /// Creates a state-driven animation that updates a State value over time.
    /// Call this in Build() to start; the animation updates via RequestRebuild.
    /// </summary>
    public static State<double> UseAnimate(
        this Component component,
        double from,
        double to,
        TimeSpan duration,
        Func<double, double>? easing = null,
        Action<double>? onComplete = null)
    {
        var state = component.UseState(from);
        var easingFunc = easing ?? Easing.EaseOut;

        // Start animation on first build (state stays at initial value).
        // RunAnimationAsync observes its own exceptions and honours cancellation
        // on Destroy() — no async void.
        if (Math.Abs(state.Value - from) < 0.001 && !component.IsAnimating)
        {
            _ = component.RunAnimationAsync(
                from, to, duration, easingFunc, state, onComplete);
        }

        return state;
    }
}
