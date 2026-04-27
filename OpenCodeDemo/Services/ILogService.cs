using System.Collections.ObjectModel;
using System.ComponentModel;

namespace OpenCodeDemo.Services;

public interface ILogService : ILogger, INotifyPropertyChanged
{
    string LogMessages { get; }
    ObservableCollection<LogEntry> LogEntries { get; }
    string LogFileName { get; set; }
    string LogPath { get; set; }
    void AppendLog(string message, StepLogLevel level = StepLogLevel.INFO);
    void ClearLog();
    void SaveLog();
}
