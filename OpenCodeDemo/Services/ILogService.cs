using System.Collections.ObjectModel;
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
    ObservableCollection<LogEntry> LogEntries { get; }
    string LogFileName { get; set; }
    string LogPath { get; set; }
    void Debug(string message);
    void Info(string message);
    void Warn(string message);
    void Error(string message);
    void AppendLog(string message, StepLogLevel level = StepLogLevel.INFO);
    void ClearLog();
    void SaveLog();
}