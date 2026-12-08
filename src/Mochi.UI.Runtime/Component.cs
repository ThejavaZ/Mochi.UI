using Mochi.UI.Core;

namespace Mochi.UI.Runtime;

/// <summary>Composable UI unit with local reactive state.</summary>
public abstract class Component
{
    private readonly List<object> _states = [];
    private int _stateCursor;

    public event Action? Invalidated;
    public bool IsMounted { get; private set; }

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

        if (index == _states.Count)
        {
            _states.Add(new State<T>(initialValue, RequestRebuild));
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

public sealed class ElementTree
{
    public Element? Root { get; private set; }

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

    private static Element Reconcile(Element? current, Widget next, Element? parent)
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

    private static void ReconcileChildren(Element parent, IReadOnlyList<Widget> widgets)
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
        IReadOnlyList<Element> existing,
        ISet<Element> used,
        int index,
        string? key)
    {
        if (key is not null)
        {
            return existing.FirstOrDefault(
                element => !used.Contains(element) && element.Widget.Key == key);
        }

        if (index < existing.Count &&
            !used.Contains(existing[index]) &&
            existing[index].Widget.Key is null)
        {
            return existing[index];
        }

        return null;
    }

    private static Element CreateElement(Widget widget, Element? parent)
    {
        var element = new MountedElement();
        element.Mount(widget, parent);

        foreach (var child in widget.GetChildren())
        {
            element.Children.Add(CreateElement(child, element));
        }

        return element;
    }

    private sealed class MountedElement : Element;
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
