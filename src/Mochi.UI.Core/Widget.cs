namespace Mochi.UI.Core;

/// <summary>Immutable description of a piece of UI.</summary>
public abstract record Widget;

/// <summary>Runtime identity for a mounted widget. Kept intentionally small for the MVP.</summary>
public abstract class Element
{
    public Widget Widget { get; private set; } = null!;

    public void Mount(Widget widget) => Widget = widget;

    public void Update(Widget widget) => Widget = widget;
}
