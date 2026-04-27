using log4net;
using log4net.Appender;
using log4net.Core;
using log4net.Layout;
using log4net.Repository;
using log4net.Repository.Hierarchy;
using Prism.Mvvm;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Reflection;

namespace OpenCodeDemo.Services;

public class LogService : BindableBase, ILogService
{
    private static ILog? _log;
    private static readonly object _logInitLock = new();
    private readonly List<ILogAppender> _appenders = new();
    private readonly object _lock = new();
    private string _logMessages = string.Empty;

    public StepLogLevel CurrentLevel { get; set; } = StepLogLevel.DEBUG;

    public ObservableCollection<LogEntry> LogEntries
    {
        get
        {
            var appender = _appenders.FirstOrDefault(a => a is MemoryAppender) as MemoryAppender;
            return appender?.Entries ?? new ObservableCollection<LogEntry>();
        }
    }

    public string LogMessages
    {
        get => _logMessages;
        private set => SetProperty(ref _logMessages, value);
    }

    public string LogFileName
    {
        get => AppConfig.LogFileName;
        set
        {
            AppConfig.LogFileName = value;
            AppConfig.Save();
            ConfigureLog4Net();
        }
    }

    public string LogPath
    {
        get => AppConfig.LogPath;
        set
        {
            AppConfig.LogPath = value;
            AppConfig.Save();
            ConfigureLog4Net();
        }
    }

    public LogService()
    {
        ConfigureLog4Net();
    }

    public void AddAppender(ILogAppender appender)
    {
        _appenders.Add(appender);
    }

    private static void ConfigureLog4Net()
    {
        lock (_logInitLock)
        {
            var logPath = AppConfig.LogPath;
            var logFileName = AppConfig.LogFileName;
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            var fullLogDir = Path.GetFullPath(Path.Combine(baseDir, logPath));

            if (!Directory.Exists(fullLogDir))
            {
                Directory.CreateDirectory(fullLogDir);
            }

            var logFile = Path.Combine(fullLogDir, logFileName);

            const string repositoryName = "OpenCodeDemoRepository";
            Hierarchy? repository = null;

            try
            {
                repository = LogManager.GetRepository(repositoryName) as Hierarchy;
            }
            catch
            {
            }

            if (repository == null)
            {
                repository = new Hierarchy();
                LogManager.CreateRepository(repositoryName);
                repository = LogManager.GetRepository(repositoryName) as Hierarchy;
            }

            if (repository != null)
            {
                repository.Root.RemoveAllAppenders();

                var rollingFileAppender = new RollingFileAppender
                {
                    Name = "DynamicRollingFileAppender",
                    File = logFile,
                    AppendToFile = true,
                    RollingStyle = RollingFileAppender.RollingMode.Date,
                    DatePattern = "_yyyy-MM-dd\".log\"",
                    StaticLogFileName = false,
                    LockingModel = new FileAppender.MinimalLock()
                };

                var patternLayout = new PatternLayout
                {
                    ConversionPattern = "%date [%level] %message%n"
                };
                patternLayout.ActivateOptions();
                rollingFileAppender.Layout = patternLayout;

                rollingFileAppender.ActivateOptions();
                repository.Root.AddAppender(rollingFileAppender);
                repository.Root.Level = Level.Debug;
                repository.Configured = true;

                _log = LogManager.GetLogger(repositoryName, MethodBase.GetCurrentMethod()?.DeclaringType ?? typeof(LogService));
            }
        }
    }

    public void Debug(string message) => AppendLog(message, StepLogLevel.DEBUG);

    public void Info(string message) => AppendLog(message, StepLogLevel.INFO);

    public void Warn(string message) => AppendLog(message, StepLogLevel.WARNING);

    public void Error(string message) => AppendLog(message, StepLogLevel.ERROR);

    public void AppendLog(string message, StepLogLevel level = StepLogLevel.INFO)
    {
        if (level < CurrentLevel) return;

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

            var log4netLevel = level switch
            {
                StepLogLevel.DEBUG => Level.Debug,
                StepLogLevel.INFO => Level.Info,
                StepLogLevel.WARNING => Level.Warn,
                StepLogLevel.ERROR => Level.Error,
                _ => Level.Info
            };
            _log?.Logger.Log(MethodBase.GetCurrentMethod()?.DeclaringType, log4netLevel, message, null);

            foreach (var appender in _appenders)
            {
                appender.Append(entry);
            }
        }
    }

    public void ClearLog()
    {
        lock (_lock)
        {
            LogMessages = string.Empty;
            foreach (var appender in _appenders)
            {
                appender.Clear();
            }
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
                content = _logMessages;
            }
            System.IO.File.WriteAllText(dialog.FileName, content);
        }
    }
}
