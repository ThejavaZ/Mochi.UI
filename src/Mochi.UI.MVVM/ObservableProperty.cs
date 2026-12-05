using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Mochi.UI.MVVM;

/// <summary>
/// Marks a field for automatic property generation with change notification.
/// Use with [ObservableProperty] on a private field in a class inheriting ObservableObject.
/// </summary>
[AttributeUsage(AttributeTargets.Field)]
public sealed class ObservablePropertyAttribute : Attribute;

/// <summary>
/// Manual implementation of observable properties without source generators.
/// Use CreateProperty to generate a reactive property from a backing field.
/// </summary>
public static class ObservableProperty
{
    /// <summary>
    /// Creates an observable property that raises PropertyChanged when the value changes.
    /// </summary>
    public static ObservableProperty<T> Create<T>(
        ObservableObject owner,
        T initialValue,
        [CallerMemberName] string? propertyName = null) =>
        new(owner, initialValue, propertyName);
}

/// <summary>
/// A reactive property that notifies its owner when the value changes.
/// </summary>
public sealed class ObservableProperty<T>
{
    private readonly ObservableObject _owner;
    private readonly string _propertyName;
    private T _value;

    public ObservableProperty(ObservableObject owner, T initialValue, string? propertyName)
    {
        _owner = owner;
        _propertyName = propertyName ?? "Value";
        _value = initialValue;
    }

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
            _owner.NotifyPropertyChanged(_propertyName);
        }
    }
}
