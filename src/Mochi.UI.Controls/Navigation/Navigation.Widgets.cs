using Mochi.UI.Core;

namespace Mochi.UI.Controls;

/// <summary>
/// A top app bar with title, leading widget, and action buttons.
/// </summary>
public sealed record AppBar(string Title) : Widget
{
    /// <summary>Gets the leading widget (e.g., back button or menu icon).</summary>
    public Widget? Leading { get; init; }

    /// <summary>Gets the action widgets displayed on the right side.</summary>
    public IReadOnlyList<Widget> Actions { get; init; } = [];

    /// <summary>Gets whether the title is centered. Default is false.</summary>
    public bool CenterTitle { get; init; } = false;

    /// <summary>Gets whether a back button is shown. Default is false.</summary>
    public bool ShowBackButton { get; init; } = false;

    /// <summary>Gets the callback for the back button.</summary>
    public Action? OnBack { get; init; }

    /// <summary>Creates a copy with a leading widget.</summary>
    public AppBar WithLeading(Widget leading) => this with { Leading = leading };

    /// <summary>Creates a copy with action widgets.</summary>
    public AppBar WithActions(params Widget[] actions) => this with { Actions = actions };

    /// <summary>Creates a copy with centered title.</summary>
    public AppBar WithCenterTitle(bool center = true) => this with { CenterTitle = center };

    /// <summary>Creates a copy with a back button.</summary>
    public AppBar WithBackButton(Action onBack) => this with { ShowBackButton = true, OnBack = onBack };

    /// <inheritdoc/>
    public override IReadOnlyList<Widget> GetChildren() =>
        new Widget?[] { Leading }.Concat(Actions).OfType<Widget>().ToArray();
}

/// <summary>
/// A floating action button with an icon, styled like Flutter's FAB.
/// </summary>
public sealed record FloatingActionButton(IconKind Icon, Action OnClick) : Widget;

/// <summary>
/// The application shell layout with slots for app bar, body, FAB, navigation,
/// drawer, dialog, snackbar, and bottom sheet.
/// </summary>
public sealed record Scaffold(
    Widget Body,
    AppBar? TopBar = null,
    FloatingActionButton? Fab = null,
    Widget? BottomBar = null,
    Drawer? SideDrawer = null,
    Dialog? ModalDialog = null,
    Snackbar? SnackBar = null,
    BottomSheet? Sheet = null) : Widget
{
    /// <inheritdoc/>
    public override IReadOnlyList<Widget> GetChildren() =>
        new Widget?[] { TopBar, Body, Fab, BottomBar, SideDrawer, ModalDialog, SnackBar, Sheet }
            .OfType<Widget>()
            .ToArray();
}

/// <summary>
/// Maximum items allowed in navigation bars per mobile design guidelines.
/// </summary>
public static class NavigationLimits
{
    /// <summary>The maximum number of navigation items (5 per Material Design).</summary>
    public const int MaxItems = 5;
}

/// <summary>A navigation destination with an optional icon and action.</summary>
public sealed record NavigationItem(
    string Label,
    IconKind? Icon = null,
    Action? OnClick = null);

/// <summary>
/// A bottom navigation bar with a maximum of 5 items.
/// </summary>
public sealed record NavigationBar(
    IReadOnlyList<string> Items,
    int SelectedIndex = 0,
    Action<int>? OnChanged = null) : Widget
{
    public IReadOnlyList<NavigationItem>? DefinedItems { get; init; }

    public NavigationBar(
        IReadOnlyList<NavigationItem> items,
        int selectedIndex = 0,
        Action<int>? onChanged = null) :
        this(items.Select(item => item.Label).ToArray(), selectedIndex, onChanged)
    {
        DefinedItems = items;
    }

    /// <summary>Gets the items limited to <see cref="NavigationLimits.MaxItems"/>.</summary>
    public IReadOnlyList<string> EffectiveItems =>
        Items.Count > NavigationLimits.MaxItems
            ? Items.Take(NavigationLimits.MaxItems).ToArray()
            : Items;

    public IReadOnlyList<NavigationItem> EffectiveNavigationItems =>
        (DefinedItems ?? Items.Select(label => new NavigationItem(label)).ToArray())
        .Take(NavigationLimits.MaxItems)
        .ToArray();

    /// <summary>Creates a NavigationBar from item strings.</summary>
    public NavigationBar(
        int selectedIndex = 0,
        Action<int>? onChanged = null,
        params string[] items) :
        this((IReadOnlyList<string>)items, selectedIndex, onChanged) { }
}

/// <summary>
/// A vertical navigation rail with a maximum of 5 items.
/// </summary>
public sealed record NavigationRail(
    IReadOnlyList<string> Items,
    int SelectedIndex = 0,
    Action<int>? OnChanged = null) : Widget
{
    public IReadOnlyList<NavigationItem>? DefinedItems { get; init; }

    public NavigationRail(
        IReadOnlyList<NavigationItem> items,
        int selectedIndex = 0,
        Action<int>? onChanged = null) :
        this(items.Select(item => item.Label).ToArray(), selectedIndex, onChanged)
    {
        DefinedItems = items;
    }

    /// <summary>Gets the items limited to <see cref="NavigationLimits.MaxItems"/>.</summary>
    public IReadOnlyList<string> EffectiveItems =>
        Items.Count > NavigationLimits.MaxItems
            ? Items.Take(NavigationLimits.MaxItems).ToArray()
            : Items;

    public IReadOnlyList<NavigationItem> EffectiveNavigationItems =>
        (DefinedItems ?? Items.Select(label => new NavigationItem(label)).ToArray())
        .Take(NavigationLimits.MaxItems)
        .ToArray();

    /// <summary>Creates a NavigationRail from item strings.</summary>
    public NavigationRail(
        int selectedIndex = 0,
        Action<int>? onChanged = null,
        params string[] items) :
        this((IReadOnlyList<string>)items, selectedIndex, onChanged) { }
}

/// <summary>
/// A navigation bar that adapts between horizontal (mobile) and vertical (desktop) layout.
/// </summary>
public sealed record AdaptiveNavigation(
    IReadOnlyList<string> Items,
    int SelectedIndex = 0,
    double Breakpoint = 700,
    Action<int>? OnChanged = null) : Widget
{
    public IReadOnlyList<NavigationItem>? DefinedItems { get; init; }

    public AdaptiveNavigation(
        IReadOnlyList<NavigationItem> items,
        int selectedIndex = 0,
        double breakpoint = 700,
        Action<int>? onChanged = null) :
        this(items.Select(item => item.Label).ToArray(), selectedIndex, breakpoint, onChanged)
    {
        DefinedItems = items;
    }

    /// <summary>Gets the items limited to <see cref="NavigationLimits.MaxItems"/>.</summary>
    public IReadOnlyList<string> EffectiveItems =>
        Items.Count > NavigationLimits.MaxItems
            ? Items.Take(NavigationLimits.MaxItems).ToArray()
            : Items;

    public IReadOnlyList<NavigationItem> EffectiveNavigationItems =>
        (DefinedItems ?? Items.Select(label => new NavigationItem(label)).ToArray())
        .Take(NavigationLimits.MaxItems)
        .ToArray();

    /// <summary>Creates an AdaptiveNavigation from item strings.</summary>
    public AdaptiveNavigation(
        int selectedIndex = 0,
        double breakpoint = 700,
        Action<int>? onChanged = null,
        params string[] items) :
        this((IReadOnlyList<string>)items, selectedIndex, breakpoint, onChanged) { }
}

/// <summary>
/// A side drawer panel that slides in from the edge.
/// </summary>
public sealed record Drawer(
    bool IsOpen,
    IReadOnlyList<Widget> Children,
    Action? OnClose = null) : Widget
{
    /// <summary>Creates a Drawer with children.</summary>
    public Drawer(bool isOpen, Action? onClose, params Widget[] children) :
        this(isOpen, (IReadOnlyList<Widget>)children, onClose) { }

    /// <summary>Creates a Drawer without close callback.</summary>
    public Drawer(bool isOpen, params Widget[] children) :
        this(isOpen, (IReadOnlyList<Widget>)children, null) { }

    /// <inheritdoc/>
    public override IReadOnlyList<Widget> GetChildren() => Children;
}
