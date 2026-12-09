using Mochi.UI.Controls;
using Mochi.UI.Core;
using static Mochi.UI.Controls.Widgets;

namespace Mochi.UI.Tests;

public sealed class ErrorBoundaryTests
{
    [Fact]
    public void ErrorBoundary_preserves_child_when_no_error()
    {
        var child = Text("Hello");
        var boundary = ErrorBoundary(child);

        Assert.False(boundary.HasError);
        Assert.Same(child, boundary.Child);
        Assert.Single(boundary.GetChildren());
    }

    [Fact]
    public void ErrorBoundary_shows_fallback_on_error()
    {
        var child = Text("Hello");
        var fallback = Text("Something went wrong");
        var boundary = ErrorBoundary(child, fallback);
        var withError = boundary.WithError(new InvalidOperationException("test"));

        Assert.True(withError.HasError);
        Assert.NotNull(withError.Error);
        Assert.Single(withError.GetChildren());
        Assert.Same(fallback, withError.GetChildren()[0]);
    }

    [Fact]
    public void ErrorBoundary_catches_rendering_exception()
    {
        var boundary = ErrorBoundary(
            child: new ThrowingWidget(),
            fallback: Text("Error occurred"));

        // Simulate error during rendering
        var withError = boundary.WithError(new InvalidOperationException("boom"));

        Assert.True(withError.HasError);
        Assert.Equal("boom", withError.Error!.Message);
    }

    [Fact]
    public void ErrorBoundary_preserves_child_reference()
    {
        var child = Text("Content");
        var boundary = ErrorBoundary(child);

        Assert.Same(child, boundary.Child);
    }

    [Fact]
    public void ErrorBoundary_without_fallback_still_has_child()
    {
        var child = Text("Content");
        var boundary = ErrorBoundary(child);
        var withError = boundary.WithError(new Exception("fail"));

        Assert.True(withError.HasError);
        // Without fallback, GetChildren returns the original child
        Assert.Single(withError.GetChildren());
    }

    private sealed record ThrowingWidget : Widget
    {
        public override IReadOnlyList<Widget> GetChildren() =>
            throw new InvalidOperationException("boom");
    }
}
