using System.Collections.ObjectModel;

namespace OpenCodeDemo.Services;

public interface ILogAppender
{
    ObservableCollection<LogEntry> Entries { get; }
    void Append(LogEntry entry);
    void Clear();
}
