public abstract class Logger
{
    protected ILoggerImplementor _implementor;

    protected Logger(ILoggerImplementor implementor)
    {
        _implementor = implementor;
    }

    public abstract void LogInfo(string message);
    public abstract void LogError(string message);
    public abstract void LogWarning(string message);
}