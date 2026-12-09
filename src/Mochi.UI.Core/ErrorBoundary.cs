namespace Mochi.UI.Core;

/// <summary>
/// Catches exceptions in child widgets and displays a fallback instead of crashing.
/// </summary>
/// <param name="Child">The child widget to protect.</param>
/// <param name="Fallback">Widget displayed when an error occurs. Default shows error message.</param>
/// <param name="OnError">Callback invoked when an error is caught.</param>
/// <example>
/// <code>
/// ErrorBoundary(
///     child: RiskyWidget(),
///     fallback: Text("Something went wrong"),
///     onError: ex => Console.WriteLine(ex.Message));
/// </code>
/// </example>
public sealed record ErrorBoundary(
    Widget Child,
    Widget? Fallback = null,
    Action<Exception>? OnError = null) : Widget
{
    /// <summary>Gets whether an error has occurred.</summary>
    public bool HasError { get; init; }

    /// <summary>The error that occurred, if any.</summary>
    public Exception? Error { get; init; }

    public override IReadOnlyList<Widget> GetChildren() =>
        HasError && Fallback is not null
            ? [Fallback]
            : [Child];

    /// <summary>Creates a copy with error state.</summary>
    public ErrorBoundary WithError(Exception exception) =>
        this with { HasError = true, Error = exception };
}

/// <summary>
/// Factory method for ErrorBoundary.
/// </summary>
public static class ErrorBoundaries
{
    /// <summary>Creates an ErrorBoundary widget.</summary>
    public static ErrorBoundary Create(
        Widget child,
        Widget? fallback = null,
        Action<Exception>? onError = null) =>
        new(child, fallback, onError);
}
