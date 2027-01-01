using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Widgets;
using static Mochi.UI.Controls.Flow;

MochiApplication.Create()
    .UseDesignSystem(DesignSystems.Fluent)
    .UseTheme(ThemeMode.System)
    .UseWindow(options =>
    {
        options.Title = "Mochi Design Gallery";
        options.Width = 900;
        options.Height = 650;
    })
    .Run<DesignGalleryPage>();

public sealed class DesignGalleryPage : Component
{
    public override Widget Build()
    {
        var selected = UseState(0);
        var systems = DesignSystems.All.ToArray();
        var current = systems[selected.Value % systems.Length];

        return Column(
            Modifier.Empty.FillMaxSize().Padding(32),
            Text("Design Gallery", 32).WithWeight(FontWeight.Bold),
            Text($"Current system: {current.Name}", 16),
            Spacer(16),
            Column(
                ForEach(
                    systems,
                    (system, index) => Button(
                        system.Name,
                        () =>
                        {
                            selected.Value = index;
                            DesignManager.Current.System = system;
                        })
                    .WithVariant(index == selected.Value
                        ? ButtonVariant.Primary
                        : ButtonVariant.Secondary))),
            Spacer(24),
            Row(
                Modifier.Empty.FillMaxWidthOfParent(),
                TextField(
                    "",
                    "Search assets",
                    _ => { })
                    .WithLabel("Search"),
                Spacer(16),
                Button("Apply", () => { })),
            Spacer(24),
            Card(
                Text("Surface preview", 20).WithWeight(FontWeight.SemiBold),
                Divider(),
                Text("The same widget tree changes its visual identity live."),
                Spacer(12),
                Row(
                    Switch(true, "Notifications"),
                    Spacer(16),
                    Checkbox(false, "Remember choice"))));
    }
}
