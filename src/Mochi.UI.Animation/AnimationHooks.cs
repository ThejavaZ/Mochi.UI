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

        // Start animation on first build (state stays at initial value)
        if (Math.Abs(state.Value - from) < 0.001 && !component.IsAnimating)
        {
            component.StartAnimation(from, to, duration, easingFunc, state, onComplete);
        }

        return state;
    }

    private static async void StartAnimation(
        this Component component,
        double from,
        double to,
        TimeSpan duration,
        Func<double, double> easing,
        State<double> state,
        Action<double>? onComplete)
    {
        component.IsAnimating = true;
        var startTime = DateTime.UtcNow;

        while (component.IsAnimating)
        {
            var elapsed = DateTime.UtcNow - startTime;
            var rawProgress = Math.Min(1, elapsed.TotalMilliseconds / duration.TotalMilliseconds);
            var eased = easing(rawProgress);
            var value = from + (to - from) * eased;

            state.Value = value;

            if (rawProgress >= 1)
            {
                component.IsAnimating = false;
                onComplete?.Invoke(value);
                break;
            }

            await Task.Delay(16);
            component.RequestRebuild();
        }
    }
}
