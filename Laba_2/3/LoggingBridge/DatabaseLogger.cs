public class DatabaseLogger : ILoggerImplementor
{
    public void Log(string message, string level)
    {
        Console.WriteLine($"Записано в БД: [{level}] {message}");
    }
}