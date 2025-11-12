public class ConsoleLogger : ILoggerImplementor
{
    public void Log(string message, string level)
    {
        Console.WriteLine($"[{level}] {DateTime.Now:HH:mm:ss}: {message}");
    }
}