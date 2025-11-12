public class FileLogger : ILoggerImplementor
{
    private string _filePath;

    public FileLogger(string filePath)
    {
        _filePath = filePath;
    }

    public void Log(string message, string level)
    {
        string logEntry = $"[{level}] {DateTime.Now:yyyy-MM-dd HH:mm:ss}: {message}";
        File.AppendAllText(_filePath, logEntry + Environment.NewLine);
        Console.WriteLine($"Записано в файл: {logEntry}");
    }
}