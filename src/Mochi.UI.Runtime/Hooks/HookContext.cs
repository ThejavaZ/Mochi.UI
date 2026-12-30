namespace Mochi.UI.Runtime;

/// <summary>
/// Stores reactive hook slots for a <see cref="Component"/> in stable build
/// order. State continuity is guaranteed by slot index across
/// <see cref="Component.Rebuild"/> calls — hooks must always be called in the
/// same order.
/// </summary>
public sealed class HookContext
{
    private readonly List<object> _slots = [];
    private int _cursor;

    public int SlotCount => _slots.Count;

    /// <summary>Reserves the next hook slot index for the current build.</summary>
    public int NextIndex() => _cursor++;

    /// <summary>
    /// Returns the existing slot or creates it once using <paramref name="create"/>.
    /// Throws when a slot changes type, catching unstable hook order early.
    /// </summary>
    public T GetOrCreate<T>(int index, Func<T> create) where T : notnull
    {
        if (index == _slots.Count)
        {
            _slots.Add(create());
        }

        if (_slots[index] is not T value)
        {
            throw new InvalidOperationException(
                $"Hook slot {index} changed type. UseState calls must keep a stable order.");
        }

        return value;
    }

    /// <summary>Resets the cursor before a new Build() pass.</summary>
    public void ResetCursor() => _cursor = 0;

    /// <summary>Releases all hook slots (used on permanent destroy).</summary>
    public void Clear()
    {
        _slots.Clear();
        _cursor = 0;
    }
}
