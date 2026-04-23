using System.ComponentModel;

namespace OpenCodeDemo.Services;

public enum StepLogLevel
{
    DEBUG,
    INFO,
    WARNING,
    ERROR
}

public interface ILogService : INotifyPropertyChanged
{
    string LogMessages { get; }
    void AppendLog(string message, StepLogLevel level = StepLogLevel.INFO);
    void ClearLog();
    void SaveLog();
}