using Mochi.UI.Core;

namespace Mochi.UI.Runtime;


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
