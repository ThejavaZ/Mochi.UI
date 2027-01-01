using Avalonia;
using AControls = global::Avalonia.Controls;
using Mochi.UI.Controls;
using Mochi.UI.Core;
using Mochi.UI.Layout;
using MochiButton = Mochi.UI.Controls.Button;

namespace Mochi.UI.Hosting.Avalonia;

internal sealed partial class AvaloniaRenderer
{
    /// <summary>
    /// Applies a measured LayoutNode to native controls.
    ///
    /// Contract (Flutter-like):
    /// - LayoutNode.Bounds are parent-local; the renderer never adds offsets.
    /// - <paramref name="root"/> is the exact cached control for the element;
    ///   its size is applied to root itself, never to an unwrapped child.
    /// - Children are positioned only inside their real visual parent Canvas.
    ///   If a control is not parented to that Canvas, we do not guess — this
    ///   prevents orphaned controls from stacking at (0,0).
    /// </summary>
    private void ApplyLayout(
        Element element,
        LayoutNode layout,
        AControls.Control root)
    {
        ApplySize(element, root, layout.Bounds);

        if (root is AControls.ScrollViewer { Content: AControls.Canvas scrollCanvas } &&
            layout.Children.Count > 0)
        {
            var extentWidth = layout.Children.Max(c => c.Bounds.X + c.Bounds.Width);
            var extentHeight = layout.Children.Max(c => c.Bounds.Y + c.Bounds.Height);
            if (double.IsFinite(extentWidth) && extentWidth > 0)
            {
                scrollCanvas.Width = extentWidth;
            }

            if (double.IsFinite(extentHeight) && extentHeight > 0)
            {
                scrollCanvas.Height = extentHeight;
            }
        }

        // SizeChanged triggers a rebuild; avoid reassigning identical sizes.
        if (!TryGetOwnerCanvas(root, out var canvas))
        {
            return;
        }

        if (element.Widget is Scaffold)
        {
            ApplyScaffoldLayout(canvas, element, layout);
            return;
        }

        var count = Math.Min(element.Children.Count, layout.Children.Count);
        for (var index = 0; index < count; index++)
        {
            var childElement = element.Children[index];
            var childControl = _controls[childElement];
            PositionChild(canvas, childControl, layout.Children[index].Bounds);
            ApplyLayout(childElement, layout.Children[index], childControl);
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
                if (panelIndex < canvas.Children.Count)
                {
                    var backdrop = canvas.Children[panelIndex++];
                    ApplySize(element, backdrop, layout.Bounds);
                    PositionChild(canvas, backdrop, new Mochi.UI.Core.Rect(0, 0, 0, 0));
                }
            }

            var childControl = _controls[childElement];
            if (!ReferenceEquals(childControl.Parent, canvas))
            {
                continue;
            }

            ApplySize(childElement, childControl, childLayout.Bounds);
            PositionChild(canvas, childControl, childLayout.Bounds);
            ApplyLayout(childElement, childLayout, childControl);
            panelIndex++;
        }
    }

    private static void ApplySize(Element element, AControls.Control control, Mochi.UI.Core.Rect bounds)
    {
        // Buttons size themselves to their content.
        if (control is AControls.Button)
        {
            return;
        }

        // Visible text wraps inside the width decided by LayoutEngine
        // (parent content box), so assigning Width never clips it (ADR-0006).
        if (element.Widget is Text { Overflow: TextOverflow.Visible })
        {
            if (double.IsFinite(bounds.Width))
            {
                SetWidthIfChanged(control, bounds.Width);
            }

            if (element.Widget.Layout.FillMaxHeight || element.Widget.Layout.FixedHeight is > 0)
            {
                SetHeightIfChanged(control, bounds.Height);
            }

            return;
        }

        SetWidthIfChanged(control, bounds.Width);
        SetHeightIfChanged(control, bounds.Height);
    }

    private static void SetWidthIfChanged(AControls.Control control, double width)
    {
        const double epsilon = 0.5;
        var current = control.Width;
        if (!double.IsFinite(current) || Math.Abs(current - width) > epsilon)
        {
            control.Width = width;
        }
    }

    private static void SetHeightIfChanged(AControls.Control control, double height)
    {
        const double epsilon = 0.5;
        var current = control.Height;
        if (!double.IsFinite(current) || Math.Abs(current - height) > epsilon)
        {
            control.Height = height;
        }
    }

    private static void PositionChild(
        AControls.Canvas canvas,
        AControls.Control child,
        Mochi.UI.Core.Rect bounds)
    {
        if (!ReferenceEquals(child.Parent, canvas))
        {
            return;
        }

        if (double.IsFinite(bounds.X))
        {
            AControls.Canvas.SetLeft(child, bounds.X);
        }

        if (double.IsFinite(bounds.Y))
        {
            AControls.Canvas.SetTop(child, bounds.Y);
        }
    }

    /// <summary>
    /// Returns the Canvas that directly owns an element's children.
    /// Null when the element has no Canvas-owned children.
    /// </summary>
    private static bool TryGetOwnerCanvas(AControls.Control root, out AControls.Canvas canvas)
    {
        var owner = root switch
        {
            AControls.Canvas c => c,
            AControls.Border { Child: AControls.Canvas c } => c,
            AControls.ScrollViewer { Content: AControls.Canvas c } => c,
            _ => null
        };

        canvas = owner!;
        return owner is not null;
    }
}
