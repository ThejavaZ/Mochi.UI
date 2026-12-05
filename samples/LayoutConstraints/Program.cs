using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Layout;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Widgets;

MochiApplication.Create()
    .UseTheme(ThemeData.Dark)
    .Run<ConstraintsPage>();

public sealed class ConstraintsPage : Component
{
    public override Widget Build()
    {
        var viewport = new Constraints(
            minWidth: 0,
            maxWidth: 480,
            minHeight: 0,
            maxHeight: 320);
        var intrinsicSize = new Size(600, 120);
        var constrainedSize = viewport.Constrain(intrinsicSize);
        var tightConstraints = viewport.Tighten(new Size(240, 80));
        var layout = LayoutEngine.Layout(
            Column(Text("First"), Text("Second")),
            viewport);

        return Column(
            Modifier.Empty
                .FillMaxSize()
                .Padding(24),
            Text("Mochi Layout Constraints"),
            Text("The layout engine playground", 16),
            Divider(),
            Text($"Viewport: 0..480 x 0..320", 14),
            Text($"Intrinsic size: {intrinsicSize.Width} x {intrinsicSize.Height}", 14),
            Text($"Constrained size: {constrainedSize.Width} x {constrainedSize.Height}", 14),
            Text(
                $"Tight size: {tightConstraints.MinWidth} x {tightConstraints.MinHeight}",
                14),
            Text($"Column size: {layout.Bounds.Width} x {layout.Bounds.Height}", 14),
            Text($"First child Y: {layout.Children[0].Bounds.Y}", 14),
            Text($"Second child Y: {layout.Children[1].Bounds.Y}", 14),
            Text("These values are calculated by Mochi.UI.Layout.", 14));
    }
}
