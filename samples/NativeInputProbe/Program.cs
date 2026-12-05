using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

BuildAvaloniaApp()
    .StartWithClassicDesktopLifetime(args);

static AppBuilder BuildAvaloniaApp() =>
    AppBuilder.Configure<ProbeApp>()
        .UseX11()
        .UseSkia()
        .UseHarfBuzz()
        .LogToTrace();

internal sealed class ProbeApp : Application
{
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is not
            Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
        {
            return;
        }

        var input = new TextBox
        {
            Width = 320,
            Height = 44,
            PlaceholderText = "Native Avalonia input",
            Padding = new Thickness(12, 8),
            Background = Brushes.White,
            Foreground = Brushes.Black,
            BorderBrush = Brushes.Gray,
            BorderThickness = new Thickness(1),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Focusable = true,
            IsTabStop = true
        };

        input.TextChanged += (_, _) =>
            Console.WriteLine($"Native text: {input.Text}");

        desktop.MainWindow = new Window
        {
            Title = "Native Input Probe",
            Width = 480,
            Height = 240,
            Content = input
        };

        desktop.MainWindow.Show();
        desktop.MainWindow.Activate();
    }
}
