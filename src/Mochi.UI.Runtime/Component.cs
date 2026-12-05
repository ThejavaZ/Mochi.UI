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
