using Prism.Mvvm;
using System.Collections.ObjectModel;
using System.IO;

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
    private string _logFileName = "app.log";
    private string _currentLogFilePath = string.Empty;
    private string _currentLogDate = string.Empty;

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

    public string LogFileName
    {
        get => _logFileName;
        set => SetProperty(ref _logFileName, value);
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
            var logLine = $"[{timestamp}] [{level}] {message}\n";
            LogMessages += logLine;
            AppendToFile(logLine);
        }

        System.Windows.Application.Current?.Dispatcher.InvokeAsync(() =>
        {
            lock (_lock)
            {
                LogEntries.Add(entry);
            }
        });
    }

    private void AppendToFile(string logLine)
    {
        if (string.IsNullOrWhiteSpace(LogFileName))
            return;

        var today = DateTime.Now.ToString("yyyy-MM-dd");
        var baseName = Path.GetFileNameWithoutExtension(LogFileName);
        var extension = Path.GetExtension(LogFileName);
        var newFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs", $"{baseName}_{today}{extension}");

        try
        {
            if (_currentLogFilePath != newFilePath)
            {
                _currentLogFilePath = newFilePath;
                _currentLogDate = today;
                var dir = Path.GetDirectoryName(newFilePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
            }

            File.AppendAllText(_currentLogFilePath, logLine);
        }
        catch
        {
        }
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