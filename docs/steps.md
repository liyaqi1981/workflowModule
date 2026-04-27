# 步骤配置与执行器

## 数据模型

### WorkflowStep
单个步骤，包含:
- `Id`: 唯一标识
- `Name`: 内部名称
- `DisplayName`: 显示名称
- `StepType`: 步骤类型
- `Parameters`: 参数字典
- `Config`: 运行时配置对象
- `Status`: 执行状态
- `ExecutionTimeMs`: 执行耗时

### StepDefinition
步骤类型元数据:
- `Type`: 类型标识
- `Name`: 名称
- `Description`: 描述
- `ParameterNames`: 参数名列表

## 配置基类

`StepConfigBase` 是所有配置的抽象基类:

```csharp
public abstract class StepConfigBase
{
    public bool ContinueOnError { get; set; }
    public Func<List<StepOptions>> GetStepOptionsCallback { get; set; }
}
```

## 步骤配置类型

| 配置 | 说明 |
|------|------|
| DelayStepConfig | 延迟毫秒数 |
| MessageBoxStepConfig | 消息文本 |
| ReadFileStepConfig | 文件路径 |
| WriteFileStepConfig | 文件路径和内容 |
| CvFindDotsStepConfig | 图像路径、配置JSON、输出路径 |
| PGSwitchStepConfig | PG型号、操作、图像名 |
| GetDataStepConfig | 数据源类型、相机设置、图像路径 |
| ImageProcessStepConfig | 算法名称、参数路径、异步标志 |
| WorkflowSequenceStepConfig | 组合配置( PG + 延迟 + 获取数据 + 图像处理) |

## 执行器

### IStepExecutor 接口
```csharp
public interface IStepExecutor
{
    string StepType { get; }
    Task<int> ExecuteAsync(WorkflowStep step, IProgress<string> progressCallback);
}
```

### 执行器注册

`StepExecutorRegistry` 通过反射自动发现并注册所有实现 `IStepExecutor` 的类。

### 执行器列表

| 执行器 | StepType | 功能 |
|--------|----------|------|
| DelayStepExecutor | Delay | Task.Delay延迟 |
| MessageBoxStepExecutor | MessageBox | MessageBox.Show |
| ReadFileStepExecutor | ReadFile | File.ReadAllText |
| WriteFileStepExecutor | WriteFile | File.WriteAllText |
| CvFindDotsStepExecutor | CvFindDots | 调用CvOledWrapper.findDotsArrayImp |
| PGSwitchStepExecutor | PGSwitch | 调用IPGService |
| GetDataStepExecutor | GetData | 获取图像到ImageDataStore |
| ImageProcessStepExecutor | ImageProcess | 在LastImageData上运行算法 |
| WorkflowSequenceStepExecutor | WorkflowSequence | 组合序列执行 |

## 动态属性面板

`DynamicPropertyPanel` 根据配置类属性自动生成编辑控件:

| 属性类型 | 控件 |
|----------|------|
| string (有BrowsePath) | TextBox + Browse按钮 |
| string (有StepOptions) | ComboBox |
| string (普通) | TextBox |
| int | IntegerUpDown |
| double | DoubleUpDown |
| bool | CheckBox |
