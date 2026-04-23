using Microsoft.Win32;
using Prism.Mvvm;

namespace OpenCodeDemo.Services;

public class LogService : BindableBase, ILogService
{
    private string _logMessages = string.Empty;

    public string LogMessages
    {
        get => _logMessages;
        private set => SetProperty(ref _logMessages, value);
    }

    public void AppendLog(string message, StepLogLevel level = StepLogLevel.INFO)
    {
        var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        LogMessages += $"[{timestamp}] [{level}] {message}\n";
    }

    public void ClearLog()
    {
        LogMessages = string.Empty;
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