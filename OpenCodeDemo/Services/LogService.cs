using Microsoft.Win32;
using Prism.Mvvm;
using System.Collections.ObjectModel;
using System.Windows;

namespace OpenCodeDemo.Services;

public class LogEntry
{
    public DateTime Timestamp { get; set; }
    public string Message { get; set; } = string.Empty;
    public StepLogLevel Level { get; set; }
}

public class LogService : BindableBase, ILogService
{
    private readonly object _lock = new();
    private string _logMessages = string.Empty;
    private ObservableCollection<LogEntry> _logEntries = new();

    public string LogMessages
    {
        get => _logMessages;
        private set => SetProperty(ref _logMessages, value);
    }

    public ObservableCollection<LogEntry> LogEntries
    {
        get => _logEntries;
        private set => SetProperty(ref _logEntries, value);
    }

    public void Debug(string message) => AppendLog(message, StepLogLevel.DEBUG);

    public void Info(string message) => AppendLog(message, StepLogLevel.INFO);

    public void Warn(string message) => AppendLog(message, StepLogLevel.WARNING);

    public void Error(string message) => AppendLog(message, StepLogLevel.ERROR);

    public void AppendLog(string message, StepLogLevel level = StepLogLevel.INFO)
    {
        var entry = new LogEntry
        {
            Timestamp = DateTime.Now,
            Message = message,
            Level = level
        };

        lock (_lock)
        {
            var timestamp = entry.Timestamp.ToString("yyyy-MM-dd HH:mm:ss.fff");
            LogMessages += $"[{timestamp}] [{level}] {message}\n";
        }

        System.Windows.Application.Current?.Dispatcher.InvokeAsync(() =>
        {
            lock (_lock)
            {
                LogEntries.Add(entry);
            }
        });
    }

    public void ClearLog()
    {
        lock (_lock)
        {
            LogMessages = string.Empty;
            System.Windows.Application.Current?.Dispatcher.InvokeAsync(() =>
            {
                LogEntries.Clear();
            });
        }
    }

    public void SaveLog()
    {
        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            Title = "保存日志",
            Filter = "日志文件 (*.log)|*.log",
            DefaultExt = ".log"
        };

        if (dialog.ShowDialog() == true)
        {
            string content;
            lock (_lock)
            {
                content = LogMessages;
            }
            System.IO.File.WriteAllText(dialog.FileName, content);
        }
    }
}