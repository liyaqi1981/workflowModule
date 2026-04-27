# 服务层详解

## LogService

日志服务，实现 `ILogService` 接口。

### 配置
- 位置: `%APPDATA%\OpenCodeDemo\app.ini`
- 日志文件名格式: `{baseName}_{yyyy-MM-dd}.log`

### 日志级别
- DEBUG
- INFO
- WARNING
- ERROR

### 输出
1. 内存 `ObservableCollection<LogEntry>` (UI绑定)
2. 文件系统 (`AppendToFile()`)

### 格式
```
[{timestamp}] [{level}] {message}
```

## ServiceRegistry

服务注册中心，管理所有设备/算法服务。

### 注册服务
| 服务 | 接口 | 实现 |
|------|------|------|
| PG设备 | IPGService | SimPGService |
| 相机 | ICameraService | SimCameraService |
| 算法 | IAlgorithmService | SimAlgorithmService, SaveImageAlgorithmService |

### 服务方法

**SimPGService:**
- `PowerOn()` / `PowerOff()`
- `CutTopImage()` / `CutBottomImage()`
- `CutImageByName(name)`

**SimCameraService:**
- `CaptureImage()` - 从 `data/test.tif` 读取

**SimAlgorithmService:**
- `BlobDetect()`
- `EdgeMatch()`
- `TemplateMatch()`

## ImageDataStore

单例图像数据存储，负责步骤间图像数据传递。

```csharp
// 存储
ImageDataStore.Instance.Set(image, key);  // key = "{stepIndex + 1}. {stepName}"
// 获取
ImageDataStore.Instance.Get(sourceStepId);
```

## WorkflowRepository

SQLite持久化，使用 **SqlSugar ORM** 框架。

- 表: `workflows`
- 存储格式: JSON序列化 `WorkflowStepsDto`

### SqlSugar 实体
```csharp
[SugarTable("Workflows")]
public class WorkflowEntity
{
    [SugarColumn(ColumnName = "Id", IsPrimaryKey = true)]
    public string Id { get; set; }

    [SugarColumn(ColumnName = "Name", IsNullable = false)]
    public string Name { get; set; }

    [SugarColumn(ColumnName = "Description")]
    public string? Description { get; set; }

    [SugarColumn(ColumnName = "StepsJson")]
    public string StepsJson { get; set; }

    [SugarColumn(ColumnName = "CreatedAt")]
    public DateTime CreatedAt { get; set; }

    [SugarColumn(ColumnName = "UpdatedAt")]
    public DateTime UpdatedAt { get; set; }
}
```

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
- `GetFullLogFilePath()` - 获取完整日志文件路径
