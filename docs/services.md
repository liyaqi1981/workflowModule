# 服务层详解

## 日志架构

采用 Appender 模式，实现日志基础设施与业务解耦。

```
┌─────────────────────────────────────────────────────────────┐
│                      业务代码                               │
│  (StepExecutors, Services, ViewModels)                      │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                       ILogger                                │
│  Debug / Info / Warn / Error                                │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                    LogService                               │
│  - 管理多个 ILogAppender                                    │
│  - 调用 log4net 写入文件                                    │
│  - 分发日志到所有 Appender                                  │
└─────────────────────────────────────────────────────────────┘
                              │
              ┌───────────────┼───────────────┐
              ▼               ▼               ▼
       ┌────────────┐ ┌────────────┐ ┌────────────┐
       │ Memory     │ │ File       │ │ Console    │
       │ Appender   │ │ Appender   │ │ Appender   │
       └────────────┘ └────────────┘ └────────────┘
              │                                   │
              ▼                                   │
       ┌─────────────────────┐                     │
       │  UI 绑定 (LogEntries) │                     │
       └─────────────────────┘                     │
```

## 接口定义

### ILogger
轻量级日志接口，业务代码使用。
```csharp
public interface ILogger
{
    void Debug(string message);
    void Info(string message);
    void Warn(string message);
    void Error(string message);
    StepLogLevel CurrentLevel { get; set; }
}
```

### ILogAppender
日志追加器接口，可扩展多种输出。
```csharp
public interface ILogAppender
{
    ObservableCollection<LogEntry> Entries { get; }
    void Append(LogEntry entry);
    void Clear();
}
```

### LogEntry
日志条目。
```csharp
public class LogEntry
{
    public DateTime Timestamp { get; set; }
    public string Message { get; set; }
    public StepLogLevel Level { get; set; }
}
```

## LogService

实现 `ILogger` 和 `ILogService` 接口。

### 配置
- 位置: `%APPDATA%\OpenCodeDemo\app.ini`
- 日志文件名格式: `{baseName}_{yyyy-MM-dd}.log`

### 日志级别
- DEBUG
- INFO
- WARNING
- ERROR

### 输出
1. **内存**: 通过 `MemoryAppender` 存储，`LogEntries` 属性供 UI 绑定
2. **文件**: 通过 log4net `RollingFileAppender` 写入

## MemoryAppender

内存追加器，UI 绑定到此获取日志条目。
```csharp
public class MemoryAppender : ILogAppender
{
    public ObservableCollection<LogEntry> Entries { get; }
    public void Append(LogEntry entry);
    public void Clear();
}
```

## ServiceRegistry

服务注册中心，管理所有设备/算法服务。

### 注册服务
| 服务 | 接口 | 实现 |
|------|------|------|
| PG设备 | IPGService | SimPGService |
| 相机 | ICameraService | SimCameraService |
| 算法 | IAlgorithmService | SimAlgorithmService, SaveImageAlgorithmService |

## ImageDataStore

单例图像数据存储，负责步骤间图像数据传递。

```csharp
// 存储
ImageDataStore.Instance.Set(image, key);
// 获取
ImageDataStore.Instance.Get(sourceStepId);
```

## WorkflowRepository

SQLite持久化，使用 **SqlSugar ORM** 框架。

- 表: `workflows`
- 存储格式: JSON序列化

## AppConfig

INI格式配置管理。

```ini
[Log]
FileName=app.log
Path=logs
```

方法:
- `Load()` - 加载配置
- `Save()` - 保存配置
- `GetLogFilePath()` - 获取日志路径
