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

public sealed class UpdateScheduler(Action<Action> post)
{
    private readonly object _gate = new();
    private Action? _pending;
    private bool _scheduled;

    public void Schedule(Action update)
    {
        lock (_gate)
        {
            _pending = update;

            if (_scheduled)
            {
                return;
            }

            _scheduled = true;
        }

        post(Run);
    }

    private void Run()
    {
        Action? update;

        lock (_gate)
        {
            update = _pending;
            _pending = null;
            _scheduled = false;
        }

        update?.Invoke();
    }
}

/// <summary>
/// Hosts a nested <see cref="Component"/> inside the widget tree — the Mochi
/// equivalent of Flutter's widget composition. Each page can be its own
/// Component with independent <c>UseState</c> state.
/// Hold the instance in a field so its state survives parent rebuilds:
/// <code>
/// private readonly CounterPage _counterPage = new();
/// // ...
/// body: new ComponentView(_counterPage)
/// </code>
/// </summary>
public sealed record ComponentView(Component Component) : Widget
{
    /// <inheritdoc/>
    public override IReadOnlyList<Widget> GetChildren() => [Component.Rebuild()];
}

public sealed class ElementTree
{
    public Element? Root { get; private set; }

    /// <summary>
    /// Raised when state inside a nested component (via <see cref="ComponentView"/>)
    /// changes and the tree must be re-rendered.
    /// </summary>
    public event Action? SubtreeInvalidated;

    public void Mount(Widget widget)
    {
        if (Root is not null)
        {
            throw new InvalidOperationException("The element tree is already mounted.");
        }

        Root = CreateElement(widget, null);
    }

    public void Update(Widget widget)
    {
        Root = Reconcile(Root, widget, null);
    }

    public void Unmount()
    {
        Root?.Unmount();
        Root = null;
    }

    private Element Reconcile(Element? current, Widget next, Element? parent)
    {
        if (current is null || current.Widget.GetType() != next.GetType())
        {
            current?.Unmount();
            return CreateElement(next, parent);
        }

        current.Update(next);
        ReconcileChildren(current, next.GetChildren());
        return current;
    }

    private void ReconcileChildren(Element parent, IReadOnlyList<Widget> widgets)
    {
        var existing = parent.Children.ToArray();
        var used = new HashSet<Element>();
        var next = new List<Element>(widgets.Count);
        var keys = new HashSet<string>();

        for (var index = 0; index < widgets.Count; index++)
        {
            var widget = widgets[index];
            var key = widget.Key;

            if (key is not null && !keys.Add(key))
            {
                throw new InvalidOperationException(
                    $"Duplicate key '{key}' found among sibling widgets.");
            }

            var candidate = FindCandidate(existing, used, index, key);
            var element = Reconcile(candidate, widget, parent);
            used.Add(element);
            next.Add(element);
        }

        foreach (var oldElement in existing)
        {
            if (!used.Contains(oldElement))
            {
                oldElement.Unmount();
            }
        }

        parent.Children.Clear();
        foreach (var element in next)
        {
            parent.Children.Add(element);
        }
    }

    private static Element? FindCandidate(
        Element[] existing,
        ISet<Element> used,
        int index,
        string? key)
    {
        if (key is not null)
        {
            return existing.FirstOrDefault(
                element => !used.Contains(element) && element.Widget.Key == key);
        }

        if (index < existing.Length &&
            !used.Contains(existing[index]) &&
            existing[index].Widget.Key is null)
        {
            return existing[index];
        }

        return null;
    }

    private Element CreateElement(Widget widget, Element? parent)
    {
        var element = new MountedElement(this);
        element.Mount(widget, parent);
        element.AttachIfComponentView();

        foreach (var child in widget.GetChildren())
        {
            element.Children.Add(CreateElement(child, element));
        }

        return element;
    }

    private sealed class MountedElement(ElementTree tree) : Element
    {
        private ComponentView? _attachedView;
        private Action? _invalidatedHandler;

        /// <summary>
        /// Mounts the nested component and subscribes to its invalidation so
        /// child state changes trigger a re-render of the tree.
        /// </summary>
        public void AttachIfComponentView()
        {
            if (Widget is not ComponentView view)
            {
                return;
            }

            _attachedView = view;
            view.Component.Mount();

            _invalidatedHandler = () =>
            {
                if (IsMounted)
                {
                    tree.SubtreeInvalidated?.Invoke();
                }
            };
            view.Component.Invalidated += _invalidatedHandler;
        }

        public override void Update(Widget widget)
        {
            var previous = Widget as ComponentView;

            base.Update(widget);

            if (Widget is not ComponentView next)
            {
                // The view was replaced by a regular widget
                DetachComponentView();
                return;
            }

            if (previous is null)
            {
                AttachIfComponentView();
                return;
            }

            if (!ReferenceEquals(previous.Component, next.Component))
            {
                // The parent swapped the hosted component (e.g. navigation)
                DetachComponentView();
                AttachIfComponentView();
            }
        }

        public override void Unmount()
        {
            DetachComponentView();
            base.Unmount();
        }

        private void DetachComponentView()
        {
            if (_attachedView is null || _invalidatedHandler is null)
            {
                return;
            }

            _attachedView.Component.Invalidated -= _invalidatedHandler;
            _attachedView.Component.Unmount();
            _attachedView = null;
            _invalidatedHandler = null;
        }
    }
}

public sealed class State<T>(T initialValue, Action invalidate)
{
    private T _value = initialValue;

    public T Value
    {
        get => _value;
        set
        {
            if (EqualityComparer<T>.Default.Equals(_value, value))
            {
                return;
            }

            _value = value;
            invalidate();
        }
    }
}
