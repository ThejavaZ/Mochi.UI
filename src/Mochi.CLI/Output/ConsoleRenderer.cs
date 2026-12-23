namespace Mochi.CLI;

public static class ConsoleRenderer
{
public static void Write(string text, ConsoleColor color)
{
    if (Console.IsOutputRedirected)
    {
        Console.Write(text);
        return;
    }

    Console.ForegroundColor = color;
    Console.Write(text);
    Console.ResetColor();
}

public static void Line(string text, ConsoleColor color)
{
    Write(text, color);
    Console.WriteLine();
}

public static void Type(string text, ConsoleColor color, int delayMs)
{
    Console.ForegroundColor = color;

    // Skip the typewriter effect when output is redirected (logs, pipes)
    if (Console.IsOutputRedirected || delayMs <= 0)
    {
        Console.Write(text);
    }
    else
    {
        foreach (var ch in text)
        {
            Console.Write(ch);
            Thread.Sleep(delayMs);
        }
    }

    Console.ResetColor();
    Console.WriteLine();
}

public static void Success(string message) =>
    Line($"  ✦ {message}", ConsoleColor.Green);

public static void Error(string message)
{
    if (!Console.IsOutputRedirected)
    {
        Console.ForegroundColor = ConsoleColor.Red;
    }

    Console.Error.WriteLine($"  ✗ {message}");

    if (!Console.IsOutputRedirected)
    {
        Console.ResetColor();
    }
}

public static void Hint(string message) =>
    Line($"    {message}", ConsoleColor.Gray);
}
