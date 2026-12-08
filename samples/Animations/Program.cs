using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Widgets;

MochiApplication.Create()
    .UseTheme(ThemeData.Dark)
    .UseWindow(options => options.Title = "Mochi Animations")
    .Run<AnimationsPage>();

public sealed class AnimationsPage : Component
{
    public override Widget Build()
    {
        var opacity = UseState(1.0);
        var translateX = UseState(0.0);
        var scale = UseState(1.0);

        return Column(
            Modifier.Empty
                .FillMaxSize()
                .Padding(24),
            Text("Animations", 28),
            Text("Tap buttons to see effects", 16),
            Divider(),

            // Fade
            Text("Fade", 18),
            Row(
                Button("Fade In", () => opacity.Value = 1.0),
                Button("Fade Out", () => opacity.Value = 0.0)),
            FadeIn(
                Card(
                    Text("This card fades", 16),
                    Divider(),
                    Text($"Opacity: {opacity.Value:F2}", 14)),
                opacity.Value),

            Divider(),

            // Slide
            Text("Slide", 18),
            Row(
                Button("Slide Right", () => translateX.Value = 50),
                Button("Slide Left", () => translateX.Value = -50),
                Button("Center", () => translateX.Value = 0)),
            SlideIn(
                Card(
                    Text("This card slides", 16),
                    Divider(),
                    Text($"TranslateX: {translateX.Value:F0}px", 14)),
                1.0,
                fromX: translateX.Value),

            Divider(),

            // Scale
            Text("Scale", 18),
            Row(
                Button("Scale Up", () => scale.Value = 1.3),
                Button("Scale Down", () => scale.Value = 0.7),
                Button("Normal", () => scale.Value = 1.0)),
            ScaleIn(
                Card(
                    Text("This card scales", 16),
                    Divider(),
                    Text($"Scale: {scale.Value:F2}x", 14)),
                1.0)
                .WithScale(scale.Value)
                .WithOpacity(1.0));
    }
}
