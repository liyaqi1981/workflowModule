# OpenCodeDemo

WPF 流程编排应用，支持 PG/相机/算法服务集成、图像数据管理、复合流程步骤。

## 技术栈

- .NET 9.0-windows (x64)
- WPF + MVVM (Prism.Unity 9.0.537)
- Extended.Wpf.Toolkit 4.6.1 (NumericUpDown)
- OpenCvSharp4 4.9.0 (图像处理)
- Microsoft.Data.Sqlite 10.0.7 (SQLite 数据库)
- xUnit + FluentAssertions (测试)

## 功能特性

- **9 种步骤类型**：Delay、MessageBox、ReadFile、WriteFile、CvFindDots、PGSwitch、GetData、ImageProcess、WorkflowSequence
- **服务集成**：PG 服务、相机服务（模拟 OpenCvSharp）、算法服务
- **图像数据管理**：ImageDataStore 单例，按显示名称存储图像数据
- **动态属性面板**：基于反射自动生成参数编辑 UI，支持静态/动态下拉选项
- **步骤拖拽排序**：ListBox 支持拖拽调整顺序
- **ContinueOnError**：每个步骤可配置出错后是否继续执行
- **SQLite 数据库**：流程保存、加载、删除、导出、导入
- **日志记录**：实时日志，支持 DEBUG/INFO/WARNING/ERROR 级别

## 步骤类型

| 类型 | 名称 | 说明 |
|------|------|------|
| Delay | 延迟 | 等待指定毫秒数 |
| MessageBox | 消息框 | 显示一个消息框 |
| ReadFile | 读取文件 | 读取文件内容 |
| WriteFile | 写入文件 | 写入内容到文件 |
| CvFindDots | 定位灯珠 | 调用 cvOled 定位灯珠 |
| PGSwitch | PG操作 | PG 按名称切图 |
| GetData | 获取数据 | 获取图像数据（相机/文件/前一步） |
| ImageProcess | 图像处理 | 使用算法进行计算 |
| WorkflowSequence | 复合流程 | 执行 PG切图→延时→获取数据→图像处理 |

## 项目结构

```
OpenCodeDemo/
├── App.xaml(.cs)                     # Prism 应用入口，DI 容器配置
├── Services/
│   ├── IPGService.cs, SimPGService.cs           # PG 服务
│   ├── ICameraService.cs, SimCameraService.cs   # 相机服务（OpenCvSharp）
│   ├── IAlgorithmService.cs, SimAlgorithmService.cs # 算法服务
│   ├── ImageDataStore.cs                        # 图像数据单例存储
│   ├── WorkflowService.cs                       # 工作流执行服务
│   └── WorkflowRepository.cs                   # SQLite 数据库操作
├── Steps/
│   ├── Executors/                               # 步骤执行器
│   │   ├── GetDataStepExecutor.cs               # 获取数据执行器
│   │   ├── ImageProcessStepExecutor.cs          # 图像处理执行器
│   │   └── WorkflowSequenceStepExecutor.cs      # 复合流程执行器
│   ├── Models/
│   │   ├── StepConfigModels.cs                 # 配置类（含 GetStepOptionsCallback）
│   │   ├── GetDataStepConfig.cs                # 数据源类型/DataSourceType
│   │   ├── ImageProcessStepConfig.cs           # 算法名称/IsAsync
│   │   ├── WorkflowSequenceStepConfig.cs      # PG 操作/相机配置/IsAsync
│   │   ├── WorkflowStep.cs                     # 步骤模型（DisplayName）
│   │   └── Workflow.cs                         # 工作流模型
│   └── Factory/
│       └── StepConfigFactory.cs               # 配置工厂（过滤 GetStepOptionsCallback）
├── ViewModels/
│   └── WorkflowViewModel.cs                    # 主 ViewModel（含动态选项）
├── Views/
│   ├── WorkflowView.xaml                       # 流程视图
│   └── DynamicPropertyPanel.cs                  # 动态属性编辑器
└── Converters/

OpenCodeDemo.Tests/                             # 44 个测试
```

## 核心设计

### ImageDataStore

图像数据按步骤显示名称（如 "1. 获取数据"）存储，支持：
- `Store(stepId, stepType, imageData)` - 存储图像
- `Get(stepId)` - 获取图像
- `GetStepIdsByType("GetData", "WorkflowSequence")` - 按类型获取步骤 ID

### GetStepOptionsCallback

动态下拉选项回调，在 `WorkflowViewModel.UpdateSelectedConfig()` 中设置：
- **SourceStepId**：返回当前步骤之前的所有 GetData/WorkflowSequence 步骤的显示名称

### ContinueOnError

`StepConfigBase.ContinueOnError`（默认 true），控制该步骤出错后是否继续执行后续步骤。

### SQLite 存储

数据库位于 `%LOCALAPPDATA%\OpenCodeDemo\workflows.db`，表结构：
- `Id`, `Name` (UNIQUE), `Description`, `StepsJson`, `CreatedAt`, `UpdatedAt`

## 使用说明

1. 输入流程名称和描述
2. 从左侧下拉框选择步骤类型，点击"添加步骤"
3. 在右侧面板中配置选中步骤的参数
4. 使用"上移"/"下移"或拖拽调整步骤顺序
5. 选择已保存流程会自动加载
6. 点击"执行流程"运行所有步骤
7. 支持保存/删除/导出/导入流程

## 添加新步骤类型

### 1. 创建执行器

```csharp
// Steps/Executors/MyStepExecutor.cs
public class MyStepExecutor : IStepExecutor
{
    public string StepType => "MyStep";
    public async Task<bool> ExecuteAsync(WorkflowStep step, Action<string, StepLogLevel> progressCallback) { ... }
}
```

### 2. 创建配置类

```csharp
// Steps/Models/MyStepConfig.cs
public class MyStepConfig : StepConfigBase
{
    public override string StepType => "MyStep";
    [DisplayName("参数1")]
    public string Param1 { get; set; } = string.Empty;
}
```

### 3. 特性说明

| 特性 | 说明 |
|------|------|
| `[DisplayName("中文名")]` | UI 显示名称 |
| `[StepOptions("opt1", "opt2")]` | 静态下拉选项 |
| `[BrowsePath(BrowsePathType.OpenFile)]` | 浏览按钮 |

## 构建

```powershell
dotnet build OpenCodeDemo/OpenCodeDemo.csproj -c Debug
```

## 测试

```powershell
dotnet test OpenCodeDemo.Tests/OpenCodeDemo.Tests.csproj
```