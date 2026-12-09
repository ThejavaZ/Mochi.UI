namespace Mochi.UI.Core;

/// <summary>
/// Accessibility properties for widgets.
/// </summary>
public sealed record AccessibilityInfo
{
    /// <summary>Label for screen readers. If null, uses widget text.</summary>
    public string? SemanticLabel { get; init; }

    /// <summary>Hint describing what happens when activated.</summary>
    public string? Hint { get; init; }

    /// <summary>Whether this widget is a live region that announces changes.</summary>
    public bool IsLiveRegion { get; init; }

    /// <summary>Priority for live region announcements.</summary>
    public LivePoliteness Politeness { get; init; } = LivePoliteness.Polite;

    /// <summary>Whether the widget is currently focused.</summary>
    public bool IsFocused { get; init; }

    /// <summary>Whether the widget can receive focus.</summary>
    public bool IsFocusable { get; init; } = true;

    /// <summary>Tab index for keyboard navigation. -1 means not tabbable.</summary>
    public int TabIndex { get; init; }

    /// <summary>Creates a copy with a semantic label.</summary>
    public AccessibilityInfo WithLabel(string label) =>
        this with { SemanticLabel = label };

    /// <summary>Creates a copy with a hint.</summary>
    public AccessibilityInfo WithHint(string hint) =>
        this with { Hint = hint };

    /// <summary>Creates a copy marked as a live region.</summary>
    public AccessibilityInfo AsLiveRegion(LivePoliteness politeness = LivePoliteness.Polite) =>
        this with { IsLiveRegion = true, Politeness = politeness };

    /// <summary>Creates a copy that is not focusable.</summary>
    public AccessibilityInfo NotFocusable() =>
        this with { IsFocusable = false, TabIndex = -1 };
}

/// <summary>
/// Live region announcement priority for screen readers.
/// </summary>
public enum LivePoliteness
{
    /// <summary>Announce only when the user is idle.</summary>
    Polite,
    /// <summary>Interrupt the user to announce immediately.</summary>
    Assertive
}

/// <summary>
/// Focus management for keyboard navigation.
/// </summary>
public sealed class FocusManager
{
    private readonly List<FocusableElement> _tabOrder = [];
    private int _currentIndex = -1;

    /// <summary>The currently focused element.</summary>
    public FocusableElement? CurrentFocus =>
        _currentIndex >= 0 && _currentIndex < _tabOrder.Count
            ? _tabOrder[_currentIndex]
            : null;

    /// <summary>Registers an element in the tab order.</summary>
    public void Register(FocusableElement element)
    {
        if (!_tabOrder.Contains(element))
        {
            _tabOrder.Add(element);
        }
    }

    /// <summary>Removes an element from the tab order.</summary>
    public void Unregister(FocusableElement element)
    {
        _tabOrder.Remove(element);
        if (_currentIndex >= _tabOrder.Count)
        {
            _currentIndex = _tabOrder.Count - 1;
        }
    }

    /// <summary>Moves focus to the next element.</summary>
    public FocusableElement? FocusNext()
    {
        if (_tabOrder.Count == 0) return null;
        _currentIndex = (_currentIndex + 1) % _tabOrder.Count;
        return CurrentFocus;
    }

    /// <summary>Moves focus to the previous element.</summary>
    public FocusableElement? FocusPrevious()
    {
        if (_tabOrder.Count == 0) return null;
        _currentIndex = _currentIndex <= 0
            ? _tabOrder.Count - 1
            : _currentIndex - 1;
        return CurrentFocus;
    }

    /// <summary>Moves focus to a specific element.</summary>
    public bool Focus(FocusableElement element)
    {
        var index = _tabOrder.IndexOf(element);
        if (index < 0) return false;
        _currentIndex = index;
        return true;
    }

    /// <summary>Clears all focus.</summary>
    public void ClearFocus() => _currentIndex = -1;

    /// <summary>Traps focus within the given elements.</summary>
    public FocusTrap CreateTrap(params FocusableElement[] elements)
    {
        foreach (var element in elements)
        {
            Register(element);
        }
        return new FocusTrap(this, elements);
    }
}

/// <summary>
/// An element that can receive focus.
/// </summary>
public sealed record FocusableElement(
    string Id,
    string Label,
    int TabIndex = 0);

/// <summary>
/// Traps focus within a set of elements (for modals/dialogs).
/// </summary>
public sealed class FocusTrap
{
    private readonly FocusManager _manager;
    private readonly FocusableElement[] _elements;

    internal FocusTrap(FocusManager manager, FocusableElement[] elements)
    {
        _manager = manager;
        _elements = elements;
    }

    /// <summary>Enters the trap, focusing the first element.</summary>
    public void Enter()
    {
        if (_elements.Length > 0)
        {
            _manager.Focus(_elements[0]);
        }
    }

    /// <summary>Exits the trap, restoring previous focus.</summary>
    public void Exit()
    {
        // Restore would go here
        _manager.ClearFocus();
    }

    /// <summary>Handles Tab key within the trap.</summary>
    public FocusableElement HandleTab(bool shiftPressed)
    {
        var current = _manager.CurrentFocus;
        var currentIndex = Array.IndexOf(_elements, current);
        if (currentIndex < 0) currentIndex = 0;

        var nextIndex = shiftPressed
            ? (currentIndex <= 0 ? _elements.Length - 1 : currentIndex - 1)
            : (currentIndex >= _elements.Length - 1 ? 0 : currentIndex + 1);

        _manager.Focus(_elements[nextIndex]);
        return _elements[nextIndex];
    }
}

/// <summary>
/// Screen reader announcements.
/// </summary>
public static class ScreenReader
{
    /// <summary>
    /// Announcement queue for screen readers.
    /// In a real implementation, this would interface with platform accessibility APIs.
    /// </summary>
    private static readonly Queue<(string Message, LivePoliteness Politeness)> _announcements = new();

    /// <summary>
    /// Queues an announcement for screen readers.
    /// </summary>
    public static void Announce(string message, LivePoliteness politeness = LivePoliteness.Polite)
    {
        _announcements.Enqueue((message, politeness));
    }

    /// <summary>
    /// Gets and clears pending announcements.
    /// </summary>
    public static IReadOnlyList<(string Message, LivePoliteness Politeness)> Drain()
    {
        var result = new List<(string, LivePoliteness)>();
        while (_announcements.Count > 0)
        {
            result.Add(_announcements.Dequeue());
        }
        return result;
    }
}
