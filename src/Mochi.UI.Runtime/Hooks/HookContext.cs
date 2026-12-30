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

    internal void RegisterEffect(
        int index,
        Func<Action?> effect,
        IReadOnlyList<object?> dependencies)
    {
        var slot = GetOrCreate(index, () => new EffectSlot());
        if (!slot.HasDependencies || !DependenciesEqual(slot.Dependencies, dependencies))
        {
            slot.Dependencies = dependencies.ToArray();
            slot.Effect = effect;
            slot.Pending = true;
        }
        else
        {
            slot.Effect = effect;
        }
    }

    internal void RunEffects()
    {
        foreach (var slot in _slots.OfType<EffectSlot>())
        {
            if (!slot.Pending)
            {
                continue;
            }

            slot.Cleanup?.Invoke();
            slot.Cleanup = slot.Effect?.Invoke();
            slot.Pending = false;
            slot.HasDependencies = true;
        }
    }

    /// <summary>Resets the cursor before a new Build() pass.</summary>
    public void ResetCursor() => _cursor = 0;

    /// <summary>Releases all hook slots (used on permanent destroy).</summary>
    public void Clear()
    {
        foreach (var slot in _slots.OfType<EffectSlot>())
        {
            slot.Cleanup?.Invoke();
        }

        _slots.Clear();
        _cursor = 0;
    }

    private static bool DependenciesEqual(
        IReadOnlyList<object?> left,
        IReadOnlyList<object?> right) =>
        left.Count == right.Count &&
        left.Zip(right).All(pair => Equals(pair.First, pair.Second));

    private sealed class EffectSlot
    {
        public IReadOnlyList<object?> Dependencies { get; set; } = [];
        public Func<Action?>? Effect { get; set; }
        public Action? Cleanup { get; set; }
        public bool HasDependencies { get; set; }
        public bool Pending { get; set; }
    }
}
