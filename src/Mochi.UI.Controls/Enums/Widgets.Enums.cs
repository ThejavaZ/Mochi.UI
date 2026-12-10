namespace Mochi.UI.Controls;

/// <summary>
/// Font weight for text rendering.
/// </summary>
public enum FontWeight
{
    /// <summary>Normal font weight.</summary>
    Normal,
    /// <summary>Bold font weight.</summary>
    Bold,
    /// <summary>Light font weight.</summary>
    Light,
    /// <summary>Medium font weight.</summary>
    Medium,
    /// <summary>Semi-bold font weight.</summary>
    SemiBold,
    /// <summary>Extra-bold font weight.</summary>
    ExtraBold
}

/// <summary>
/// Font slant style for text rendering.
/// </summary>
public enum FontSlant
{
    /// <summary>Normal, upright text.</summary>
    Normal,
    /// <summary>Italic text.</summary>
    Italic,
    /// <summary>Oblique text.</summary>
    Oblique
}

/// <summary>
/// Text overflow behavior when content exceeds available space.
/// </summary>
public enum TextOverflow
{
    /// <summary>Clip text at the boundary.</summary>
    Clip,
    /// <summary>Show ellipsis (...) when text is truncated.</summary>
    Ellipsis,
    /// <summary>Allow text to overflow visibly.</summary>
    Visible
}

/// <summary>
/// Visual variant for button styling.
/// </summary>
public enum ButtonVariant
{
    /// <summary>Primary action button with filled background.</summary>
    Primary,
    /// <summary>Secondary action button with subtle background.</summary>
    Secondary,
    /// <summary>Destructive action button with red background.</summary>
    Danger,
    /// <summary>Ghost button with transparent background.</summary>
    Ghost
}

/// <summary>
/// Icon kinds available in the Mochi icon system.
/// </summary>
public enum IconKind
{
    /// <summary>Add/plus icon.</summary>
    Add,
    /// <summary>Close/X icon.</summary>
    Close,
    /// <summary>Menu/hamburger icon.</summary>
    Menu,
    /// <summary>Settings/gear icon.</summary>
    Settings,
    /// <summary>Visible/eye icon.</summary>
    Visibility,
    /// <summary>Hidden/eye-off icon.</summary>
    VisibilityOff,
    /// <summary>Home icon.</summary>
    Home,
    /// <summary>Search/magnifier icon.</summary>
    Search,
    /// <summary>Back arrow icon.</summary>
    ArrowBack,
    /// <summary>More/ellipsis icon.</summary>
    More
}
