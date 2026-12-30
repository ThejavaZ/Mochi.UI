using Avalonia.Controls;
using Avalonia.Media;
using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Hosting.Avalonia;
using Mochi.UI.Runtime;
using static Mochi.UI.Controls.Widgets;
using MFontWeight = Mochi.UI.Controls.FontWeight;
using MTextAlignment = Mochi.UI.Controls.TextAlignment;

namespace Mochi.UI.Tests;

public sealed class TextStyleTests
{
    [Fact]
    public void text_style_controls_typography_without_changing_layout_alignment()
    {
        var tree = new ElementTree();
        tree.Mount(
            Text("hello")
                .WithTextStyle(new TextStyle
                {
                    FontSize = 32,
                    Weight = MFontWeight.Bold,
                    Alignment = MTextAlignment.Center,
                    LetterSpacing = 1.5,
                    LineHeight = 1.4,
                    Transform = TextTransform.Uppercase,
                    Underline = true
                }));

        var control = Assert.IsType<TextBlock>(
            new AvaloniaRenderer(ThemeData.Default)
                .Render(tree.Root!, new Mochi.UI.Core.Size(240, 100)));

        Assert.Equal("HELLO", control.Text);
        Assert.Equal(32, control.FontSize);
        Assert.Equal(Avalonia.Media.FontWeight.Bold, control.FontWeight);
        Assert.Equal(Avalonia.Media.TextAlignment.Center, control.TextAlignment);
        Assert.Equal(1.5, control.LetterSpacing);
        Assert.Equal(44.8, control.LineHeight, 2);
        Assert.NotNull(control.TextDecorations);
    }

    [Fact]
    public void text_alignment_helper_is_distinct_from_parent_layout_alignment()
    {
        var text = Text("Centered")
            .WithTextAlignment(MTextAlignment.Center);

        Assert.Equal(LayoutAlignment.Start, text.Layout.HorizontalAlignment);
        Assert.Equal(MTextAlignment.Center, text.Typography!.Alignment);
    }
}
