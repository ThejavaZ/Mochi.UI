namespace Mochi.UI.Core;

/// <summary>
/// Resolves application-owned asset paths such as
/// <c>Assets/Images/logo.png</c> without exposing filesystem or renderer
/// details in widget definitions.
/// </summary>
public static class AssetResolver
{
    private static Func<string, string?>? _resolver;

    /// <summary>Installs the host's resolver.</summary>
    public static void Configure(Func<string, string?> resolver) =>
        _resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));

    /// <summary>
    /// Returns a host-resolved path or stream-friendly identifier for
    /// <paramref name="assetPath"/>. Returns null when unresolved.
    /// </summary>
    public static string? Resolve(string assetPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(assetPath);
        var normalized = assetPath.Replace('\\', '/').TrimStart('/');
        if (normalized.Contains("..", StringComparison.Ordinal))
        {
            return null;
        }

        return _resolver?.Invoke(normalized) ?? normalized;
    }

    public static void Reset() => _resolver = null;
}
