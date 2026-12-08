using Mochi.UI.Core;

namespace Mochi.UI.Animation;

/// <summary>
/// Types of gestures that can be detected.
/// </summary>
public enum GestureType
{
    /// <summary>Single tap/click.</summary>
    Tap,
    /// <summary>Double tap.</summary>
    DoubleTap,
    /// <summary>Long press.</summary>
    LongPress,
    /// <summary>Swipe gesture.</summary>
    Swipe,
    /// <summary>Drag gesture.</summary>
    Drag,
    /// <summary>Pinch/zoom gesture.</summary>
    Pinch
}

/// <summary>
/// Direction of a swipe or drag gesture.
/// </summary>
public enum SwipeDirection
{
    /// <summary>Swipe left.</summary>
    Left,
    /// <summary>Swipe right.</summary>
    Right,
    /// <summary>Swipe up.</summary>
    Up,
    /// <summary>Swipe down.</summary>
    Down
}

/// <summary>
/// Information about a detected gesture.
/// </summary>
public sealed record GestureEvent(
    GestureType Type,
    double X,
    double Y,
    double DeltaX = 0,
    double DeltaY = 0,
    SwipeDirection? Direction = null,
    double Velocity = 0);

/// <summary>
/// Detects gestures on a widget.
/// </summary>
/// <example>
/// <code>
/// GestureDetector(
///     onTap: () => Print("Tapped"),
///     onLongPress: () => Print("Long pressed"),
///     onSwipe: dir => Print($"Swiped {dir}"),
///     child: Text("Tap me"));
/// </code>
/// </example>
public sealed record GestureDetector(
    Widget Child,
    Action? OnTap = null,
    Action? OnDoubleTap = null,
    Action? OnLongPress = null,
    Action<SwipeDirection>? OnSwipe = null,
    Action<GestureEvent>? OnGesture = null) : Mochi.UI.Core.Widget
{
    public override IReadOnlyList<Widget> GetChildren() => [Child];
}
