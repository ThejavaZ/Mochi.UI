using Mochi.UI.Core;

namespace Mochi.UI.Controls;

/// <summary>
/// Wraps content with a navigation transition animation.
/// </summary>
public sealed record AnimatedContent(
    Widget Child,
    NavigationTransition Transition = NavigationTransition.None) : Widget
{
    /// <inheritdoc/>
    public override IReadOnlyList<Widget> GetChildren() => [Child];
}

/// <summary>
/// A horizontal progress bar.
/// </summary>
public sealed record ProgressBar(
    double Value = 0,
    double Maximum = 100,
    bool IsIndeterminate = false) : Widget;

/// <summary>
/// A circular progress indicator.
/// </summary>
public sealed record ProgressRing(bool IsActive = true, double Size = 32) : Widget;

/// <summary>
/// A surface container with background and border.
/// </summary>
public sealed record Card(IReadOnlyList<Widget> Children) : Widget
{
    /// <summary>Creates a Card from child widgets.</summary>
    public Card(params Widget[] children) : this((IReadOnlyList<Widget>)children) { }

    /// <summary>Creates a Card with a layout modifier.</summary>
    public Card(Modifier modifier, params Widget[] children) : this((IReadOnlyList<Widget>)children)
    {
        Layout = modifier;
    }

    /// <inheritdoc/>
    public override IReadOnlyList<Widget> GetChildren() => Children;
}

/// <summary>
/// A modal dialog overlay.
/// </summary>
public sealed record Dialog(
    bool IsOpen,
    string Title,
    IReadOnlyList<Widget> Children,
    Action? OnClose = null,
    bool FocusTrap = true) : Widget
{
    /// <summary>Creates a Dialog with children.</summary>
    public Dialog(
        bool isOpen,
        string title,
        Action? onClose,
        params Widget[] children) :
        this(isOpen, title, (IReadOnlyList<Widget>)children, onClose) { }

    /// <summary>Creates a Dialog without close callback.</summary>
    public Dialog(bool isOpen, string title, params Widget[] children) :
        this(isOpen, title, (IReadOnlyList<Widget>)children, null) { }

    /// <summary>Creates a copy with focus trapping enabled or disabled.</summary>
    public Dialog WithFocusTrap(bool enabled = true) =>
        this with { FocusTrap = enabled };

    /// <inheritdoc/>
    public override IReadOnlyList<Widget> GetChildren() => Children;
}

/// <summary>
/// An inline alert message.
/// </summary>
public sealed record Alert(string Message, string Severity = "Info") : Widget;

/// <summary>
/// A transient snackbar notification.
/// </summary>
public sealed record Snackbar(string Message, bool IsVisible = true) : Widget;

/// <summary>
/// A bottom sheet overlay panel.
/// </summary>
public sealed record BottomSheet(
    bool IsOpen,
    IReadOnlyList<Widget> Children,
    Action? OnClose = null) : Widget
{
    /// <summary>Creates a BottomSheet with children.</summary>
    public BottomSheet(bool isOpen, Action? onClose, params Widget[] children) :
        this(isOpen, (IReadOnlyList<Widget>)children, onClose) { }

    /// <summary>Creates a BottomSheet without close callback.</summary>
    public BottomSheet(bool isOpen, params Widget[] children) :
        this(isOpen, (IReadOnlyList<Widget>)children, null) { }

    /// <inheritdoc/>
    public override IReadOnlyList<Widget> GetChildren() => Children;
}

/// <summary>
/// A tooltip that appears on hover/focus of its child.
/// </summary>
public sealed record Tooltip(string Message, Widget Child) : Widget
{
    /// <inheritdoc/>
    public override IReadOnlyList<Widget> GetChildren() => [Child];
}

/// <summary>
/// A scrollable container for content that exceeds available space.
/// </summary>
public sealed record ScrollView(IReadOnlyList<Widget> Children) : Widget
{
    /// <summary>Creates a ScrollView from child widgets.</summary>
    public ScrollView(params Widget[] children) : this((IReadOnlyList<Widget>)children) { }

    /// <inheritdoc/>
    public override IReadOnlyList<Widget> GetChildren() => Children;
}

/// <summary>
/// A scrollable list of items.
/// </summary>
public sealed record ListView(IReadOnlyList<Widget> Children) : Widget
{
    /// <summary>Creates a ListView from child widgets.</summary>
    public ListView(params Widget[] children) : this((IReadOnlyList<Widget>)children) { }

    /// <inheritdoc/>
    public override IReadOnlyList<Widget> GetChildren() => Children;
}
