namespace Mochi.UI.Runtime;

/// <summary>A stable mutable reference that does not trigger a rebuild.</summary>
public sealed class Ref<T>(T value)
{
    public T Value { get; set; } = value;
}
