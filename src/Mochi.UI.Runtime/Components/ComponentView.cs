using Mochi.UI.Core;

namespace Mochi.UI.Runtime;

/// </summary>
public sealed record ComponentView(Component Component) : Widget
{
    /// <inheritdoc/>
    public override IReadOnlyList<Widget> GetChildren() => [Component.Rebuild()];
}
