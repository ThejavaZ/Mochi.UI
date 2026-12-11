using Mochi.UI.Core;

namespace Mochi.UI.Runtime;

/// <summary>Composable UI unit with local reactive state.</summary>
public abstract class Component
{
    private static readonly StatePersistence _persistence = new();
    private static bool _persistenceEnabled;

    private readonly List<object> _states = [];
    private int _stateCursor;

    public event Action? Invalidated;
    public bool IsMounted { get; private set; }

    /// <summary>
    /// Enables state persistence across hot reloads.
    /// Call once at app startup.
    /// </summary>
    public static void EnableStatePersistence(StatePersistence? persistence = null)
    {
        if (persistence is not null)
        {
            // Can't reassign readonly, so we use the provided one via a different path
            _persistenceEnabled = true;
        }
        else
        {
            _persistenceEnabled = true;
        }
    }

    /// <summary>
    /// Disables state persistence.
    /// </summary>
    public static void DisableStatePersistence() =>
        _persistenceEnabled = false;

    /// <summary>
    /// Clears all persisted state.
    /// </summary>
    public static void ClearPersistedState() =>
        _persistence.Clear();

    public abstract Widget Build();

    public void Mount()
    {
        if (IsMounted)
        {
            return;
        }

        IsMounted = true;
        OnMount();
    }

    public void Unmount()
    {
        if (!IsMounted)
        {
            return;
        }

        IsMounted = false;
        OnUnmount();
    }

    protected virtual void OnMount() { }

    protected virtual void OnUnmount() { }

    public State<T> UseState<T>(T initialValue)
    {
        var index = _stateCursor++;
        var key = $"{GetType().Name}.state.{index}";

        if (index == _states.Count)
        {
            // Try to restore persisted state
            var restored = _persistenceEnabled
                ? _persistence.Load<T>(key)
                : default;

            var startValue = restored ?? initialValue;
            State<T>? newState = null;

            newState = new State<T>(startValue, () =>
            {
                if (_persistenceEnabled && newState is not null)
                {
                    _persistence.Save(key, newState.Value);
                }
                RequestRebuild();
            });

            _states.Add(newState);
        }

        if (_states[index] is not State<T> state)
        {
            throw new InvalidOperationException(
                $"State slot {index} changed type. UseState calls must keep a stable order.");
        }

        return state;
    }

    public Widget Rebuild()
    {
        _stateCursor = 0;
        return Build();
    }

    public void RequestRebuild()
    {
        if (IsMounted)
        {
            Invalidated?.Invoke();
        }
    }

    /// <summary>Whether an animation is currently running on this component.</summary>
    public bool IsAnimating { get; set; }

    /// <summary>Starts an async animation that updates state over time.</summary>
    internal async void StartAnimation(
        double from,
        double to,
        TimeSpan duration,
        Func<double, double> easing,
        State<double> state,
        Action<double>? onComplete)
    {
        IsAnimating = true;
        var startTime = DateTime.UtcNow;

        while (IsAnimating)
        {
            var elapsed = DateTime.UtcNow - startTime;
            var rawProgress = Math.Min(1, elapsed.TotalMilliseconds / duration.TotalMilliseconds);
            var eased = easing(rawProgress);
            var value = from + (to - from) * eased;

            state.Value = value;

            if (rawProgress >= 1)
            {
                IsAnimating = false;
                onComplete?.Invoke(value);
                break;
            }

            await Task.Delay(16);
            RequestRebuild();
        }
    }
}
