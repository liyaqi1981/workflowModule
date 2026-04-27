using System.Collections.ObjectModel;

namespace OpenCodeDemo.Services;

public class MemoryAppender : ILogAppender
{
    public ObservableCollection<LogEntry> Entries { get; } = new();

    public void Append(LogEntry entry)
    {
        System.Windows.Application.Current?.Dispatcher.InvokeAsync(() =>
        {
            Entries.Add(entry);
        });
    }

    public void Clear()
    {
        System.Windows.Application.Current?.Dispatcher.InvokeAsync(() =>
        {
            Entries.Clear();
        });
    }
}
