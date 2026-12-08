using Mochi.UI.Animation;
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
        // These animate automatically over time
        var fade = this.UseAnimate(0.0, 1.0, TimeSpan.FromMilliseconds(600));
        var slide = this.UseAnimate(-100.0, 0.0, TimeSpan.FromMilliseconds(500));
        var scale = this.UseAnimate(0.8, 1.0, TimeSpan.FromMilliseconds(400));

        return Column(
            Modifier.Empty
                .FillMaxSize()
                .Padding(24),
            Text("Mochi Animations", 28),
            Text("Watch the cards animate on load", 16),
            Divider(),

            // Fade animation
            Text($"Fade: {fade.Value:F2}", 18),
            FadeIn(
                Card(
                    Text("This card fades in", 16),
                    Divider(),
                    Text("Opacity animates from 0 to 1", 14)),
                fade.Value),

            Divider(),

            // Slide animation
            Text($"Slide: {slide.Value:F0}px", 18),
            SlideIn(
                Card(
                    Text("This card slides in", 16),
                    Divider(),
                    Text("Slides from -100 to 0", 14)),
                1.0,
                fromX: -slide.Value),

            Divider(),

            // Scale animation
            Text($"Scale: {scale.Value:F2}x", 18),
            ScaleIn(
                Card(
                    Text("This card scales in", 16),
                    Divider(),
                    Text("Scales from 0.8 to 1.0", 14)),
                (scale.Value - 0.8) / 0.2));
    }
}
