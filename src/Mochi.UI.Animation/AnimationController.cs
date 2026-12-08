namespace Mochi.UI.Animation;

/// <summary>
/// Controls the state and timing of an animation.
/// </summary>
public sealed class AnimationController
{
    private readonly DateTime _startTime;
    private readonly TimeSpan _duration;
    private readonly Func<double, double> _easing;
    private readonly Action<double> _onUpdate;
    private readonly Action? _onComplete;

    /// <summary>Whether the animation is currently running.</summary>
    public bool IsRunning { get; private set; }

    /// <summary>The current progress from 0 to 1.</summary>
    public double Progress { get; private set; }

    /// <summary>Whether the animation has completed.</summary>
    public bool IsCompleted { get; private set; }

    /// <summary>
    /// Creates an animation controller.
    /// </summary>
    /// <param name="duration">Animation duration.</param>
    /// <param name="easing">Easing function. Default is linear.</param>
    /// <param name="onUpdate">Called on each frame with progress 0-1.</param>
    /// <param name="onComplete">Called when animation finishes.</param>
    public AnimationController(
        TimeSpan duration,
        Func<double, double>? easing = null,
        Action<double>? onUpdate = null,
        Action? onComplete = null)
    {
        _duration = duration;
        _easing = easing ?? Easing.Linear;
        _onUpdate = onUpdate ?? (_ => { });
        _onComplete = onComplete;
        _startTime = DateTime.UtcNow;
        IsRunning = true;
    }

    /// <summary>
    /// Updates the animation. Call this on each frame.
    /// </summary>
    /// <returns>True if the animation is still running.</returns>
    public bool Tick()
    {
        if (!IsRunning)
        {
            return false;
        }

        var elapsed = DateTime.UtcNow - _startTime;
        var rawProgress = Math.Min(1, elapsed.TotalMilliseconds / _duration.TotalMilliseconds);

        Progress = _easing(rawProgress);
        _onUpdate(Progress);

        if (rawProgress >= 1)
        {
            IsRunning = false;
            IsCompleted = true;
            _onComplete?.Invoke();
            return false;
        }

        return true;
    }

    /// <summary>Stops the animation immediately.</summary>
    public void Stop()
    {
        IsRunning = false;
    }

    /// <summary>Resets the animation to the beginning.</summary>
    public void Reset()
    {
        IsRunning = true;
        IsCompleted = false;
        Progress = 0;
    }
}
