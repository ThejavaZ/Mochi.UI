using System.ComponentModel;

namespace Mochi.UI.MVVM;

/// <summary>
/// One-way binding from a ViewModel property to the UI.
/// Notifies when the source property changes.
/// </summary>
public sealed class Binding<T>
{
    private readonly INotifyPropertyChanged _source;
    private readonly string _propertyName;
    private readonly Action? _onChanged;

    public Binding(
        INotifyPropertyChanged source,
        string propertyName,
        Action? onChanged = null)
    {
        _source = source;
        _propertyName = propertyName;
        _onChanged = onChanged;
        _source.PropertyChanged += OnPropertyChanged;
    }

    /// <summary>
    /// Gets or sets the value on the source.
    /// </summary>
    public T? Value
    {
        get => GetSourceValue();
        set => SetSourceValue(value);
    }

    /// <summary>
    /// Releases the event subscription.
    /// </summary>
    public void Dispose() =>
        _source.PropertyChanged -= OnPropertyChanged;

    private void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == _propertyName)
        {
            _onChanged?.Invoke();
        }
    }

    private T? GetSourceValue()
    {
        var property = _source.GetType().GetProperty(_propertyName);
        return property?.GetValue(_source) is T value ? value : default;
    }

    private void SetSourceValue(T? value)
    {
        var property = _source.GetType().GetProperty(_propertyName);
        if (property is not null && property.CanWrite)
        {
            property.SetValue(_source, value);
        }
    }
}

/// <summary>
/// Two-way binding between a ViewModel property and the UI.
/// </summary>
public sealed class TwoWayBinding<T>
{
    private readonly Binding<T> _binding;

    public TwoWayBinding(
        INotifyPropertyChanged source,
        string propertyName,
        Action? onChanged = null)
    {
        _binding = new Binding<T>(source, propertyName, onChanged);
    }

    public T? Value
    {
        get => _binding.Value;
        set => _binding.Value = value;
    }

    public void Dispose() =>
        _binding.Dispose();
}

/// <summary>
/// Factory methods for creating bindings.
/// </summary>
public static class MvvmBinding
{
    /// <summary>
    /// Creates a one-way binding from a ViewModel property.
    /// </summary>
    public static Binding<T> OneWay<T>(
        INotifyPropertyChanged source,
        string propertyName,
        Action? onChanged = null) =>
        new(source, propertyName, onChanged);

    /// <summary>
    /// Creates a two-way binding between a ViewModel property and the UI.
    /// </summary>
    public static TwoWayBinding<T> TwoWay<T>(
        INotifyPropertyChanged source,
        string propertyName,
        Action? onChanged = null) =>
        new(source, propertyName, onChanged);
}
