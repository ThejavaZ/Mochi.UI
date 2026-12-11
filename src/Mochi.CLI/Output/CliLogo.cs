namespace Mochi.CLI;

public static class CliLogo
{
public static void Print(string version)
{
    var lines = new List<string>();

    using (var stream = typeof(Program).Assembly.GetManifestResourceStream("logo.ansi"))
    {
        if (stream is not null)
        {
            using var reader = new StreamReader(stream);
            var art = reader.ReadToEnd().Split('\n');
            lines.AddRange(art);
        }
    }

    var info = new[]
    {
        "",
        $"  Mochi.UI v{version} · Declarative UI for .NET",
        "  Pure C# · No XAML",
        "",
    };

    Console.WriteLine();

    // The art already carries ANSI colors, so print it as-is
    foreach (var line in lines)
    {
        Console.WriteLine(line);
    }

    // Type the info text out character by character
    foreach (var line in info)
    {
        ConsoleRenderer.Type(line, ConsoleColor.Gray, delayMs: 12);
    }
}
}
