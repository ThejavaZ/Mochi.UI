using Mochi.UI.Core;
using Mochi.UI.Controls;
using Mochi.UI.Runtime;

namespace NamespaceA
{
    public sealed class SameName : Mochi.UI.Runtime.Component
    {
        public override Widget Build() => new Mochi.UI.Controls.Text("A");
    }
}

namespace NamespaceB
{
    public sealed class SameName : Mochi.UI.Runtime.Component
    {
        public override Widget Build() => new Mochi.UI.Controls.Text("B");
    }
}
