using Mochi.UI.Core;

namespace Mochi.UI.Runtime;

/// <summary>Composable UI unit with local reactive state and lifecycle.</summary>
public abstract class Component
{
    private static StatePersistence _persistence = new();
    private static bool _persistenceEnabled;
    public static ServiceRegistry Services { get; } = new();

    private CancellationTokenSource? _animationCts;

    /// <summary>Hook slots owned by this component (stable across rebuilds).</summary>
    internal HookContext Hooks { get; } = new();

    /// <summary>
    /// Optional stable key prefix for persisted state. Defaults to
    /// <see cref="Type.FullName"/> so components with the same simple name in
    /// different namespaces never collide. Set this when multiple instances of
    /// the same type need independent persisted state.
    /// </summary>
    public string? PersistenceKeyPrefix { get; init; }

    public event Action? Invalidated;
    public bool IsMounted { get; private set; }

    /// <summary>
    /// Enables state persistence across hot reloads, optionally supplying the
    /// storage instance used by the host.
    /// </summary>
    public static void EnableStatePersistence(StatePersistence? persistence = null)
    {
        _persistence = persistence ?? new StatePersistence();
        _persistenceEnabled = true;
    }

    /// <summary>Disables state persistence.</summary>
    public static void DisableStatePersistence() =>
        _persistenceEnabled = false;

    /// <summary>Clears all persisted state.</summary>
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

    /// <summary>
    /// Detaches the component from the visual tree while preserving its hooks
    /// and state (e.g. switching tabs). Use <see cref="Destroy"/> for permanent
    /// removal.
    /// </summary>
    public void Unmount()
    {
        if (!IsMounted)
        {
            return;
        }

        IsMounted = false;
        OnUnmount();
    }

    /// <summary>
    /// Permanently destroys the component: cancels animations, releases hook
    /// slots and clears persisted state for this instance.
    /// </summary>
    public void Destroy()
    {
        Unmount();
        _animationCts?.Cancel();
        _animationCts?.Dispose();
        _animationCts = null;
        IsAnimating = false;

        if (_persistenceEnabled)
        {
            _persistence.ClearPrefix(PersistenceKeyPrefix ?? GetType().FullName!);
        }

        Hooks.Clear();
    }

    protected virtual void OnMount() { }

    protected virtual void OnUnmount() { }

    public State<T> UseState<T>(T initialValue)
    {
        var index = Hooks.NextIndex();
        var key = $"{PersistenceKeyPrefix ?? GetType().FullName}.state.{index}";

        return Hooks.GetOrCreate(index, () =>
        {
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

            return newState;
        });
    }

    /// <summary>
    /// Runs an effect after the current build when its dependencies change.
    /// The returned action is called before the next run and on destruction.
    /// </summary>
    public void UseEffect(
        Func<Action?> effect,
        params object?[] dependencies)
    {
        var index = Hooks.NextIndex();
        Hooks.RegisterEffect(index, effect, dependencies);
    }

    public void UseEffect(Action effect, params object?[] dependencies) =>
        UseEffect(() =>
        {
            effect();
            return null;
        }, dependencies);

    /// <summary>Returns a stable mutable reference without invalidating the component.</summary>
    public Ref<T> UseRef<T>(T initialValue)
    {
        var index = Hooks.NextIndex();
        return Hooks.GetOrCreate(index, () => new Ref<T>(initialValue));
    }

    /// <summary>Memoizes a value until one of its dependencies changes.</summary>
    public T UseMemo<T>(Func<T> compute, params object?[] dependencies)
    {
        ArgumentNullException.ThrowIfNull(compute);
        var index = Hooks.NextIndex();
        var slot = Hooks.GetOrCreate(index, () => new MemoSlot<T>());
        if (!slot.Initialized ||
            !DependenciesEqual(slot.Dependencies, dependencies))
        {
            slot.Value = compute();
            slot.Dependencies = dependencies.ToArray();
            slot.Initialized = true;
        }

        return slot.Value!;
    }

    public T UseService<T>() where T : notnull => Services.GetRequired<T>();

    public Widget Rebuild()
    {
        Hooks.ResetCursor();
        var widget = Build();
        Hooks.RunEffects();
        return widget;
    }

    public void RequestRebuild()
    {
        if (IsMounted)
        {
            Invalidated?.Invoke();
        }
    }

    /// <summary>Whether an animation is currently running on this component.</summary>
    public bool IsAnimating { get; private set; }

    /// <summary>
    /// Runs a cancellable state-driven animation. Cancelling a previous
    /// animation is automatic when a new one starts or the component is
    /// destroyed. Exceptions are never swallowed in <c>async void</c>.
    /// </summary>
    internal async Task RunAnimationAsync(
        double from,
        double to,
        TimeSpan duration,
        Func<double, double> easing,
        State<double> state,
        Action<double>? onComplete,
        CancellationToken cancellationToken = default)
    {
        _animationCts?.Cancel();
        _animationCts?.Dispose();

        var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        _animationCts = cts;
        IsAnimating = true;
        var startTime = DateTime.UtcNow;

        try
        {
            while (!cts.Token.IsCancellationRequested)
            {
                var elapsed = DateTime.UtcNow - startTime;
                var rawProgress = Math.Min(
                    1, elapsed.TotalMilliseconds / Math.Max(1, duration.TotalMilliseconds));
                var eased = easing(rawProgress);
                var value = from + (to - from) * eased;

                state.Value = value;

                if (rawProgress >= 1)
                {
                    onComplete?.Invoke(value);
                    break;
                }

                await Task.Delay(16, cts.Token);
                RequestRebuild();
            }
        }
        catch (OperationCanceledException)
        {
            // Expected when cancelled by Destroy() or a newer animation.
        }
        finally
        {
            if (ReferenceEquals(_animationCts, cts))
            {
                IsAnimating = false;
                _animationCts = null;
            }

            cts.Dispose();
        }
    }

    private static bool DependenciesEqual(
        IReadOnlyList<object?> left,
        IReadOnlyList<object?> right) =>
        left.Count == right.Count &&
        left.Zip(right).All(pair => Equals(pair.First, pair.Second));

    private sealed class MemoSlot<T>
    {
        public T? Value { get; set; }
        public IReadOnlyList<object?> Dependencies { get; set; } = [];
        public bool Initialized { get; set; }
    }
}
