using Microsoft.Win32;
using Prism.Mvvm;
using System.Collections.ObjectModel;

namespace OpenCodeDemo.Services;

public class LogEntry
{
    public DateTime Timestamp { get; set; }
    public string Message { get; set; } = string.Empty;
    public StepLogLevel Level { get; set; }
}

public class LogService : BindableBase, ILogService
{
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

    public void AppendLog(string message, StepLogLevel level = StepLogLevel.INFO)
    {
        var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        LogMessages += $"[{timestamp}] [{level}] {message}\n";

        LogEntries.Add(new LogEntry
        {
            Timestamp = DateTime.Now,
            Message = message,
            Level = level
        });
    }

    public void ClearLog()
    {
        LogMessages = string.Empty;
        LogEntries.Clear();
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
            System.IO.File.WriteAllText(dialog.FileName, LogMessages);
        }
    }
}