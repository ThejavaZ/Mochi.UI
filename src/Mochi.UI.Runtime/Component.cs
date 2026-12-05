using Mochi.UI.Core;

namespace Mochi.UI.Runtime;

/// <summary>Composable UI unit with local reactive state.</summary>
public abstract class Component
{
    private readonly List<object> _states = [];
    private int _stateCursor;

    public event Action? Invalidated;

    public abstract Widget Build();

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

    private void Invalidate() => Invalidated?.Invoke();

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
