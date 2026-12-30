using Mochi.UI.Core;

namespace Mochi.UI.Controls;

/// <summary>
/// Declarative control-flow helpers for composing widgets in C#.
///
/// These are plain helpers returning widgets or widget arrays — not new tree
/// node types. Layout and reconciliation stay owned by
/// <c>Mochi.UI.Layout</c> and <c>Mochi.UI.Runtime</c> (see ADR-0005, ADR-0009).
/// Import with <c>using static Mochi.UI.Controls.Flow;</c>.
/// </summary>
public static class Flow
{
    /// <summary>
    /// Renders <paramref name="thenWidget"/> when the condition is true,
    /// otherwise <paramref name="elseWidget"/> or an empty <see cref="Spacer"/>.
    /// </summary>
    public static Widget If(
        bool condition,
        Widget thenWidget,
        Widget? elseWidget = null) =>
        condition ? thenWidget : elseWidget ?? new Spacer();

    /// <summary>
    /// Maps a collection to widgets, optionally assigning stable
    /// <see cref="Widget.Key"/> values so the element tree reuses matching
    /// elements when items are reordered, inserted or removed.
    /// </summary>
    public static Widget[] ForEach<T>(
        IEnumerable<T> items,
        Func<T, Widget> builder,
        Func<T, string>? keySelector = null) =>
        ForEach(items, (item, _) => builder(item), keySelector);

    /// <summary>Same as above with access to the item index.</summary>
    public static Widget[] ForEach<T>(
        IEnumerable<T> items,
        Func<T, int, Widget> builder,
        Func<T, string>? keySelector = null) =>
        items.Select((item, index) =>
        {
            var widget = builder(item, index);
            return keySelector is null
                ? widget
                : widget with { Key = keySelector(item) };
        }).ToArray();

    /// <summary>
    /// Maps indices <c>0..count-1</c> to widgets, keyed by index.
    /// </summary>
    public static Widget[] For(int count, Func<int, Widget> builder) =>
        Enumerable.Range(0, Math.Max(0, count))
            .Select(index => builder(index) with { Key = index.ToString() })
            .ToArray();

    /// <summary>
    /// Selects the widget associated with <paramref name="value"/>, or an empty
    /// <see cref="Spacer"/> when no branch matches.
    /// </summary>
    public static Widget When<T>(
        T value,
        params (T Case, Widget Widget)[] branches)
    {
        foreach (var (caseValue, widget) in branches)
        {
            if (EqualityComparer<T>.Default.Equals(caseValue, value))
            {
                return widget;
            }
        }

        return new Spacer();
    }
}
