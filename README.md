# OpenCodeDemo

WPF 流程编排应用，支持步骤配置、执行、日志记录和保存加载。

## 技术栈

- .NET 9.0-windows (x64)
- WPF + MVVM (Prism.Unity 9.0.537)
- Extended.Wpf.Toolkit 4.6.1 (NumericUpDown)
- xUnit + FluentAssertions (测试)

## 功能特性

- **步骤编排**：支持添加、删除、排序（上下移动）步骤
- **步骤类型**：延迟、消息框、读取文件、写入文件、定位灯珠
- **动态属性面板**：基于反射自动生成参数编辑 UI
- **日志记录**：实时日志，支持 DEBUG/INFO/WARNING/ERROR 级别
- **保存加载**：流程序列化为 JSON，支持保存和加载

## 项目结构

```
OpenCodeDemo/
├── App.xaml(.cs)                 # Prism 应用入口，DI 容器配置
├── Models/                        # 通用模型
│   └── *.cs                      # 主窗口、视图等模型
├── ViewModels/
│   └── WorkflowViewModel.cs       # 主 ViewModel
├── Views/
│   ├── MainWindow.xaml(.cs)      # 主窗口（仅容器）
│   ├── WorkflowView.xaml(.cs)     # 流程视图
│   ├── DynamicPropertyPanel.cs   # 动态属性编辑器（反射生成 UI）
│   └── ConfigTemplateSelector.cs   # 配置模板选择器
├── Services/
│   ├── IWorkflowService.cs        # 工作流服务接口
│   ├── WorkflowService.cs         # 工作流服务（自动发现步骤）
│   ├── ILogService.cs            # 日志服务接口
│   ├── LogService.cs             # 日志服务实现
│   ├── ICvOledService.cs        # cvOled 服务接口
│   ├── CvOledService.cs         # cvOled 服务实现
│   └── CvOledWrapper.cs         # cvOled.dll P/Invoke 声明
├── Steps/                         # 步骤相关（自包含）
│   ├── Executors/
│   │   ├── IStepExecutor.cs      # 执行器接口
│   │   ├── StepExecutorRegistry.cs # 执行器注册表（反射自动发现）
│   │   ├── DelayStepExecutor.cs   # 延迟执行器
│   │   ├── MessageBoxStepExecutor.cs # 消息框执行器
│   │   ├── ReadFileStepExecutor.cs # 读文件执行器
│   │   ├── WriteFileStepExecutor.cs # 写文件执行器
│   │   └── CvFindDotsStepExecutor.cs # 定位灯珠执行器
│   ├── Models/
│   │   ├── WorkflowStep.cs       # 步骤模型
│   │   ├── StepParameter.cs      # 步骤参数模型
│   │   ├── StepDefinition.cs     # 步骤定义
│   │   ├── StepConfigModels.cs   # 配置类（Delay/MessageBox/ReadFile/WriteFile/CvFindDots）
│   │   └── StepAttributes.cs     # [BrowsePath] 特性定义
│   └── Factory/
│       └── StepConfigFactory.cs  # 配置工厂
└── Converters/

OpenCodeDemo.Tests/
├── WorkflowViewModelTests.cs      # ViewModel 单元测试
├── WorkflowServiceTests.cs        # Service 单元测试
├── MainWindowUITests.cs           # UI 集成测试
├── WorkflowStepTests.cs           # Model 单元测试
└── InverseBoolConverterTests.cs  # Converter 单元测试
```

## 步骤类型

| 类型 | 名称 | 参数 |
|------|------|------|
| Delay | 延迟步骤 | Delay |
| MessageBox | 消息框步骤 | Message |
| ReadFile | 读取文件步骤 | FilePath |
| WriteFile | 写入文件步骤 | FilePath, Content |
| CvFindDots | 定位灯珠步骤 | ImagePath, CfgJson, PositionPath |

## 使用说明

1. 从左侧下拉框选择步骤类型，点击"添加步骤"
2. 在右侧面板中配置选中步骤的参数（路径参数有浏览按钮）
3. 使用"上移"/"下移"调整步骤顺序
4. 点击"执行流程"运行所有步骤
5. 日志区域实时显示执行信息
6. 支持"保存流程"和"加载流程"（JSON 格式）

## 添加新步骤类型

架构基于反射自动发现，只需创建两个文件即可添加新步骤。

### 1. 创建执行器

```csharp
// Services/MyStepExecutor.cs
using OpenCodeDemo.Models;

namespace OpenCodeDemo.Services;

public class MyStepExecutor : IStepExecutor
{
    public string StepType => "MyStep";

    public Task<bool> ExecuteAsync(WorkflowStep step, Action<string, StepLogLevel> progressCallback)
    {
        return Task.Run(() =>
        {
            var param1 = step.Parameters.FirstOrDefault(p => p.Name == "Param1");
            progressCallback?.Invoke($"执行 MyStep: {param1?.Value}", StepLogLevel.INFO);
            return true;
        });
    }
}
```

### 2. 创建配置类

```csharp
// Models/MyStepConfig.cs
using System.ComponentModel;

namespace OpenCodeDemo.Models;

public class MyStepConfig : StepConfigBase
{
    public override string StepType => "MyStep";

    [DisplayName("参数1")]
    public string Param1 { get; set; } = string.Empty;

    [DisplayName("超时时间")]
    public int Timeout { get; set; } = 5000;

    [DisplayName("配置文件"), BrowsePath(BrowsePathType.OpenFile)]
    public string ConfigPath { get; set; } = string.Empty;
}
```

### 3. 特性说明

| 特性 | 位置 | 说明 |
|------|------|------|
| `[DisplayName("中文名")]` | 属性 | UI 显示名称 |
| `[BrowsePath(BrowsePathType.OpenFile)]` | string 属性 | 添加浏览按钮（打开文件） |
| `[BrowsePath(BrowsePathType.SaveFile)]` | string 属性 | 添加浏览按钮（保存文件） |
| `[BrowsePath(BrowsePathType.ImageFile)]` | string 属性 | 添加浏览按钮（图像文件） |
| `[BrowsePath(BrowsePathType.PositionFile)]` | string 属性 | 添加浏览按钮（位置数据文件） |

### 4. 浏览类型

```csharp
public enum BrowsePathType
{
    OpenFile,      // 打开文件对话框
    SaveFile,      // 保存文件对话框
    ImageFile,     // 打开图像文件 (*.tif;*.tiff;*.cvraw)
    PositionFile   // 保存位置数据 (*.dat;*.csv)
}
```

### 5. 无需修改的文件

以下文件由反射自动处理，**无需修改**：
- `WorkflowService.cs`
- `WorkflowViewModel.cs`
- `WorkflowView.xaml`
- `StepConfigFactory.cs`
- `DynamicPropertyPanel.cs`

## 构建

```powershell
dotnet build OpenCodeDemo/OpenCodeDemo.csproj -c Debug
```

## 测试

```powershell
dotnet test OpenCodeDemo.Tests/OpenCodeDemo.Tests.csproj
```

## DI 容器配置 (App.xaml.cs)

```csharp
containerRegistry.RegisterSingleton<ILogService, LogService>();
containerRegistry.RegisterSingleton<ICvOledService, CvOledService>();
containerRegistry.RegisterSingleton<IWorkflowService, WorkflowService>();
containerRegistry.RegisterSingleton<WorkflowViewModel>();
```

## 日志服务

- 实现 `INotifyPropertyChanged`，实时刷新日志 UI
- 日志级别：`DEBUG`、`INFO`、`WARNING`、`ERROR`
- 时间戳格式：`yyyy-MM-dd HH:mm:ss.fff`

## cvOled.dll 集成

- P/Invoke 声明位于 `Native/CvOledWrapper.cs`
- 服务封装位于 `Services/CvOledService.cs`
- 初始化时自动调用 `CvOledInit()`
- 应用退出时自动调用 `CvOledRealse()`
