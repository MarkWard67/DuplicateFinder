namespace DuplicateFinderLib.Logging;

public class ConsoleLogger : ILogger
{
    public void LogInfo(object subject)
    {
        Log(subject, ConsoleColor.Green, true);
    }

    public void LogWarning(object subject)
    {
        Log(subject, ConsoleColor.Red, false);
    }

    private static void Log(object subject, ConsoleColor colour, bool includeTimestamp)
    {
        var message = subject switch
        {
            string s => s,
            ICsvLog csvLog => csvLog.ToCsv(),
            _ => $"{subject}"
        };

        var originalColour = Console.ForegroundColor;

        if (includeTimestamp)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write($"[{DateTime.Now:HH:mm:ss}] ");
        }

        Console.ForegroundColor = colour;
        Console.WriteLine(message);

        Console.ForegroundColor = originalColour;
    }
}