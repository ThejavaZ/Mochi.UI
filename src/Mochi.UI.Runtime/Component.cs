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

    protected State<T> UseState<T>(T initialValue)
    {
        var index = _stateCursor++;

        if (index == _states.Count)
        {
            _states.Add(new State<T>(initialValue, Invalidate));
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

    private void Invalidate()
    {
        if (IsMounted)
        {
            Invalidated?.Invoke();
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
        var sharedCount = Math.Min(parent.Children.Count, widgets.Count);

        for (var index = 0; index < sharedCount; index++)
        {
            parent.Children[index] = Reconcile(parent.Children[index], widgets[index], parent);
        }

        for (var index = sharedCount; index < widgets.Count; index++)
        {
            parent.Children.Add(CreateElement(widgets[index], parent));
        }

        while (parent.Children.Count > widgets.Count)
        {
            var lastIndex = parent.Children.Count - 1;
            parent.Children[lastIndex].Unmount();
            parent.Children.RemoveAt(lastIndex);
        }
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
