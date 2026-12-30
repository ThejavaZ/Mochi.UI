using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Flow;
using static Mochi.UI.Controls.Widgets;

MochiApplication.Create()
    .UseTheme(ThemeMode.Light)
    .UseWindow(options =>
    {
        options.Title = "Mochi Flow Helpers";
        options.Width = 720;
        options.Height = 760;
    })
    .Run<FlowDemo>();

/// <summary>
/// Demonstrates If, ForEach, For and When — all plain C# helpers returning
/// widgets, with stable keys for reconciliation.
/// </summary>
public sealed class FlowDemo : Component
{
    private readonly string[] _names = ["Alpha", "Beta", "Gamma", "Delta"];

    public override Widget Build()
    {
        var status = UseState("ready");
        var reversed = UseState(false);
        var visibleCount = UseState(3);

        var items = reversed.Value ? _names.Reverse().ToArray() : _names;

        return Scaffold(
            topBar: AppBar("Flow Helpers").WithCenterTitle(),
            body: Column(
                Modifier.Empty.FillMaxSize().Padding(24),
                Text("Control-flow helpers", 24).WithWeight(FontWeight.Bold),
                Spacer(8),
                Text("If / ForEach / For / When — pure C#, stable keys", 14)
                    with { TextColor = ThemeData.Default.MutedText },
                Spacer(16),

                // When: select a widget by value
                When(status.Value,
                    ("loading", Card(Text("Loading materials...", 16))),
                    ("error", Card(Text("Could not load materials.", 16))),
                    ("ready", Text($"Status: {status.Value}"))),
                Spacer(12),
                Row(
                    Button("Ready", () => status.Value = "ready"),
                    Spacer(8),
                    Button("Loading", () => status.Value = "loading"),
                    Spacer(8),
                    Button("Error", () => status.Value = "error")),
                Spacer(16),

                // If: conditional branch (with and without else)
                If(visibleCount.Value > 0,
                    Text($"Showing {visibleCount.Value} of {_names.Length}")),
                Spacer(8),
                Row(
                    Button("Less", () => visibleCount.Value = Math.Max(0, visibleCount.Value - 1)),
                    Spacer(8),
                    Button("More", () => visibleCount.Value = Math.Min(_names.Length, visibleCount.Value + 1)),
                    Spacer(8),
                    Button("Reverse", () => reversed.Value = !reversed.Value)),
                Spacer(16),

                // ForEach: keyed by item identity so reordering reuses elements
                Card(
                    Column(
                        Modifier.Empty.Padding(16),
                        ForEach(
                            items.Take(visibleCount.Value),
                            (name, index) => Text($"{index + 1}. {name}", 16),
                            keySelector: name => name))),
                Spacer(16),

                // For: keyed by index
                Row(For(
                    Math.Min(4, visibleCount.Value),
                    index => Button($"#{index + 1}", () => { })))));
}
}
