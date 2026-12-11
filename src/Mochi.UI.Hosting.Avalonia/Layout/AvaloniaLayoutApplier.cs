using Avalonia;
using AControls = global::Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Layout;
using MochiButton = Mochi.UI.Controls.Button;
using AFontWeight = global::Avalonia.Media.FontWeight;
using MFontWeight = Mochi.UI.Controls.FontWeight;

namespace Mochi.UI.Hosting.Avalonia;

internal sealed partial class AvaloniaRenderer
{
    private void ApplyLayout(
        Element element,
        LayoutNode layout,
        AControls.Control root)
    {
        var native = GetNativeControl(root);

        // Buttons size to their content, don't force width/height
        if (element.Widget is not MochiButton)
        {
            if (double.IsFinite(layout.Bounds.Width))
            {
                root.Width = layout.Bounds.Width;
            }

            if (double.IsFinite(layout.Bounds.Height))
            {
                root.Height = layout.Bounds.Height;
            }
        }

        if (element.Widget is AnimatedContent && layout.Children.Count > 0)
        {
            var childElement = element.Children[0];
            var childLayout = layout.Children[0];
            var childControl = _controls[childElement];
            childControl.Width = childLayout.Bounds.Width;
            childControl.Height = childLayout.Bounds.Height;
            ApplyLayout(childElement, childLayout, childControl);
            return;
        }

        if (native is not AControls.Panel panel)
        {
            return;
        }

        if (element.Widget is Scaffold && native is AControls.Canvas canvas)
        {
            ApplyScaffoldLayout(canvas, element, layout);
            return;
        }

        var childCount = Math.Min(element.Children.Count, layout.Children.Count);
        for (var index = 0; index < childCount; index++)
        {
            var childElement = element.Children[index];
            var childLayout = layout.Children[index];
            var childControl = _controls[childElement];

            if (panel is AControls.Canvas)
            {
                AControls.Canvas.SetLeft(childControl, childLayout.Bounds.X);
                AControls.Canvas.SetTop(childControl, childLayout.Bounds.Y);
            }

            ApplyLayout(childElement, childLayout, childControl);
        }
    }

    private void ApplyScaffoldLayout(
        AControls.Canvas canvas,
        Element element,
        LayoutNode layout)
    {
        var panelIndex = 0;

        for (var index = 0; index < element.Children.Count; index++)
        {
            var childElement = element.Children[index];
            var childLayout = layout.Children[index];

            if (childElement.Widget is Drawer { IsOpen: true } ||
                childElement.Widget is Dialog { IsOpen: true } ||
                childElement.Widget is BottomSheet { IsOpen: true })
            {
                var backdrop = canvas.Children[panelIndex++];
                backdrop.Width = layout.Bounds.Width;
                backdrop.Height = layout.Bounds.Height;
                AControls.Canvas.SetLeft(backdrop, 0);
                AControls.Canvas.SetTop(backdrop, 0);
            }

            var childControl = canvas.Children[panelIndex++];
            childControl.Width = childLayout.Bounds.Width;
            childControl.Height = childLayout.Bounds.Height;
            AControls.Canvas.SetLeft(childControl, childLayout.Bounds.X);
            AControls.Canvas.SetTop(childControl, childLayout.Bounds.Y);
            ApplyLayout(childElement, childLayout, childControl);
        }
    }
}
