namespace Mochi.UI.Core;

public sealed class WindowOptions
{
    public string Title { get; set; } = "Mochi UI";
    public double Width { get; set; } = 480;
    public double Height { get; set; } = 320;
    public double MinWidth { get; set; } = 320;
    public double MinHeight { get; set; } = 240;
    public bool CanResize { get; set; } = true;
    public bool CanMaximize { get; set; } = true;
    public bool CanMinimize { get; set; } = true;
}
