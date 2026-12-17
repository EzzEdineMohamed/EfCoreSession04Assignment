namespace NationalBank.Helpers;

public static class ConsoleUi
{
    public static void Success(string message) => WriteColored(message, ConsoleColor.Green);
    public static void Info(string message) => WriteColored(message, ConsoleColor.Cyan);
    public static void Error(string message) => WriteColored(message, ConsoleColor.Red);

    public static void Title(string title) => Console.WriteLine($"--- {title} ---");

    public static void Pause()
    {
        Console.WriteLine();
        Console.Write("Press any key to return to the menu...");
        try
        {
            Console.ReadKey(intercept: true);
        }
        catch (InvalidOperationException)
        {
            Console.ReadLine();   // input is redirected (no real console)
        }
    }

    public static void Clear()
    {
        try { Console.Clear(); }
        catch (IOException) { Console.WriteLine(); }
    }

    private static void WriteColored(string message, ConsoleColor color)
    {
        var previous = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ForegroundColor = previous;
    }
}
