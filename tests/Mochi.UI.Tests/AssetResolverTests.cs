using Mochi.UI.Core;

namespace Mochi.UI.Tests;

public sealed class AssetResolverTests : IDisposable
{
    public void Dispose() => AssetResolver.Reset();

    [Fact]
    public void resolver_normalizes_paths_and_rejects_traversal()
    {
        AssetResolver.Configure(path => $"/app/{path}");

        Assert.Equal("/app/Assets/Images/logo.png",
            AssetResolver.Resolve("Assets\\Images\\logo.png"));
        Assert.Null(AssetResolver.Resolve("../secret.png"));
    }
}
