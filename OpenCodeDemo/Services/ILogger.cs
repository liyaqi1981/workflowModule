namespace OpenCodeDemo.Services;

public enum StepLogLevel
{
    DEBUG,
    INFO,
    WARNING,
    ERROR
}

public class LogEntry
{
    public DateTime Timestamp { get; set; }
    public string Message { get; set; } = string.Empty;
    public StepLogLevel Level { get; set; }
}

public interface ILogger
{
    void Debug(string message);
    void Info(string message);
    void Warn(string message);
    void Error(string message);
    StepLogLevel CurrentLevel { get; set; }
}
