using Mochi.UI.Runtime;
using Mochi.UI.Core;

namespace Mochi.UI.Controls;

/// <summary>Groups form fields while keeping state in an explicit controller.</summary>
public sealed record Form(
    IReadOnlyList<Widget> Children,
    FormController? Controller = null) : Widget
{
    public Form(FormController? controller = null, params Widget[] children) :
        this((IReadOnlyList<Widget>)children, controller)
    {
    }

    public override IReadOnlyList<Widget> GetChildren() => Children;
}
