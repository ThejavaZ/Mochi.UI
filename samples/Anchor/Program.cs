using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Anchor;
using static Mochi.UI.Controls.Widgets;

MochiApplication.Create()
    .UseTheme(ThemeMode.Light)
    .UseWindow(options =>
    {
        options.Title = "Mochi Anchor";
        options.Width = 480;
        options.Height = 680;
    })
    .Run<AnchorDemo>();

public sealed class AnchorDemo : Component
{
    public override Widget Build()
    {
        var tab = UseState(0);

        return Scaffold(
            topBar: AppBar("Anchor").WithCenterTitle(),
            body: tab.Value == 0 ? AnchorsPage() : FillPage(),
            bottomBar: NavigationBar(
                tab.Value,
                value => tab.Value = value,
                "Anchors", "Fill"));
    }

    private static Widget AnchorsPage() =>
        Column(
            Modifier.Empty.FillMaxSize().Padding(24),
            Text("Anchor helpers", 24).WithWeight(FontWeight.Bold),
            Text("Parent-relative alignment — no new layout nodes", 14)
                with { TextColor = ThemeData.Default.MutedText },
            Spacer(20),

            // Right: anchor inside a full-width Row
            Row(
                Modifier.Empty.FillMaxWidthOfParent(),
                Text("Right-aligned:", 16),
                Right(Button("Right", () => { }))),
            Spacer(20),

            // Center: centered in the parent's content box
            Center(Text("Centered in parent", 16)),
            Spacer(20),

            // Bottom: anchored to the bottom of the parent content box
            Bottom(
                Row(
                    Button("Cancel", () => { }).WithVariant(ButtonVariant.Secondary),
                    Spacer(12),
                    Button("Confirm", () => { }))));

    private static Widget FillPage() =>
        Column(
            Modifier.Empty.FillMaxSize().Padding(24),
            Text("Anchor.Fill", 24).WithWeight(FontWeight.Bold),
            Text("Fills all remaining space in the parent", 14)
                with { TextColor = ThemeData.Default.MutedText },
            Spacer(16),
            Fill(
                Card(
                    Column(
                        Modifier.Empty.Padding(20),
                        Text("This card fills the parent", 18),
                        Spacer(8),
                        Text("Fill = FillMaxSize + Expanded + Stretch", 14)
                            with { TextColor = ThemeData.Default.MutedText }))));
}
