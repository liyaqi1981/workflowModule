# 测试用例文档

本文档列出所有测试用例，按测试类组织。

## 测试统计

- **测试类数量**: 5
- **测试用例总数**: 52

---

## 1. InverseBoolConverterTests (4 个测试)

InverseBoolConverter 转换器测试

| # | 测试名称 | 描述 |
|---|----------|------|
| 1 | `Convert_TrueValue_ReturnsFalse` | Convert方法：输入true返回false |
| 2 | `Convert_FalseValue_ReturnsTrue` | Convert方法：输入false返回true |
| 3 | `ConvertBack_TrueValue_ReturnsFalse` | ConvertBack方法：输入true返回false |
| 4 | `ConvertBack_FalseValue_ReturnsTrue` | ConvertBack方法：输入false返回true |

---

## 2. WorkflowStepTests (6 个测试)

WorkflowStep 模型测试

| # | 测试名称 | 描述 |
|---|----------|------|
| 1 | `WorkflowStep_NewInstance_HasUniqueId` | 新实例具有唯一ID |
| 2 | `WorkflowStep_Parameters_CanBeModified` | Parameters集合可以修改 |
| 3 | `StepParameter_PropertyChanged_RaisesEvent` | StepParameter值变更时触发PropertyChanged事件 |
| 4 | `WorkflowStep_Name_PropertyChangeRaisesEvent` | WorkflowStep Name属性变更时触发事件 |
| 5 | `WorkflowStep_StepType_CanBeSet` | StepType属性可以设置 |
| 6 | `StepParameter_Value_CanBeUpdated` | StepParameter的Value可以更新 |

---

## 3. WorkflowServiceTests (6 个测试)

WorkflowService 服务测试

| # | 测试名称 | 描述 |
|---|----------|------|
| 1 | `GetAvailableSteps_ReturnsEightStepTypes` | 返回9种步骤类型（Delay, MessageBox, ReadFile, WriteFile, CvFindDots, PGSwitch, GetData, ImageProcess, WorkflowSequence） |
| 2 | `ExecuteStepAsync_DelayStep_ReturnsTrue` | 延迟步骤执行成功返回true |
| 3 | `ExecuteWorkflowAsync_MultipleSteps_ExecutesInOrder` | 多步骤按顺序执行 |
| 4 | `ExecuteStepAsync_UnknownStepType_ReturnsFalse` | 未知步骤类型返回false |
| 5 | `ExecuteStepAsync_DelayStep_RespectsDuration` | 延迟步骤遵守设定的延迟时间 |
| 6 | `GetAvailableSteps_ContainsCorrectParameterNames` | 各步骤类型包含正确的参数名 |

---

## 4. MainWindowUITests (10 个测试)

MainWindow UI测试

| # | 测试名称 | 描述 |
|---|----------|------|
| 1 | `MainWindow_Loaded_HasCorrectTitle` | 窗口标题正确："OpenCodeDemo - 流程编排与执行" |
| 2 | `MainWindow_Loaded_HasContentControl` | 窗口包含ContentControl |
| 3 | `MainWindow_DataContext_IsWorkflowViewModel` | DataContext类型为WorkflowViewModel |
| 4 | `MainWindowViewModel_InitialState_HasNoSteps` | 初始状态无步骤 |
| 5 | `MainWindowViewModel_InitialState_HasEightAvailableSteps` | 初始状态有9个可用步骤 |
| 6 | `MainWindowViewModel_InitialState_IsNotExecuting` | 初始状态未执行 |
| 7 | `MainWindowViewModel_InitialState_LogMessagesIsEmpty` | 初始日志为空 |
| 8 | `AddStepCommand_CanExecute_IsTrueInitially` | AddStepCommand初始可执行 |
| 9 | `StepDefinition_HasCorrectProperties` | StepDefinition具有正确的名称、描述和参数 |
| 10 | `MainWindow_ContainsWorkflowView` | 窗口包含WorkflowView |
| 11 | `WorkflowStep_DefaultValues_AreCorrect` | WorkflowStep默认值正确 |
| 12 | `StepParameter_DefaultValues_AreCorrect` | StepParameter默认值正确 |

---

## 5. WorkflowViewModelTests (26 个测试)

WorkflowViewModel 视图模型测试

### 5.1 步骤加载测试 (1)

| # | 测试名称 | 描述 |
|---|----------|------|
| 1 | `AvailableSteps_LoadedWithEightSteps` | 加载9种步骤类型 |

### 5.2 添加步骤测试 (2)

| # | 测试名称 | 描述 |
|---|----------|------|
| 2 | `AddStep_WithValidDefinition_AddsStepToList` | 有效定义添加步骤到列表 |
| 3 | `AddStep_WithNullDefinition_DoesNotAddStep` | null定义不添加步骤 |
| 4 | `AddStep_SetsSelectedStepToNewlyAddedStep` | 添加后自动选中 |
| 5 | `AddStep_CreatesCorrectParameters_ForDelayStep` | Delay步骤创建正确参数 |
| 6 | `AddStep_DelayStep_HasDefaultDelayValueOf1000` | Delay步骤默认值为1000 |
| 7 | `AddStep_CreatesCorrectParameters_ForReadFileStep` | ReadFile步骤创建正确参数 |
| 8 | `AddStep_CreatesCorrectParameters_ForWriteFileStep` | WriteFile步骤创建正确参数 |

### 5.3 删除步骤测试 (3)

| # | 测试名称 | 描述 |
|---|----------|------|
| 9 | `RemoveStep_WithSelectedStep_RemovesFromList` | 有选中时删除步骤 |
| 10 | `RemoveStep_WithNoSelectedStep_DoesNothing` | 无选中时不执行 |
| 11 | `SelectedStep_AfterRemoval_SelectsLastRemainingStep` | 删除后选中最后一个 |

### 5.4 执行命令测试 (4)

| # | 测试名称 | 描述 |
|---|----------|------|
| 12 | `ExecuteWorkflowCommand_CanExecute_WhenStepsExistAndNotExecuting` | 有步骤且未执行时可执行 |
| 13 | `ExecuteWorkflowCommand_CannotExecute_WhenNoSteps` | 无步骤时不可执行 |
| 14 | `ExecuteWorkflowCommand_CannotExecute_WhenExecuting` | 执行中时不可执行 |

### 5.5 保存/加载测试 (5)

| # | 测试名称 | 描述 |
|---|----------|------|
| 15 | `SaveAndLoadWorkflow_PreservesAllStepData` | 保存和加载保留所有步骤数据 |
| 16 | `LoadWorkflow_RecoversMultipleStepTypes` | 加载恢复多种步骤类型 |
| 17 | `SaveWorkflow_ExcludesConfigProperty` | 保存时排除Config属性 |

### 5.6 复制流程测试 (6)

| # | 测试名称 | 描述 |
|---|----------|------|
| 18 | `CopyWorkflow_WithSteps_CreatesIndependentCopy` | 有步骤时创建独立副本 |
| 19 | `CopyWorkflow_CopiedStepConfigIsIndependent_FromOriginal` | 副本配置与原配置独立 |
| 20 | `CopyWorkflow_CanAddStepsAfterCopy` | 复制后可添加步骤 |
| 21 | `CopyWorkflow_CanRemoveStepsAfterCopy` | 复制后可删除步骤 |
| 22 | `CopyWorkflow_CanModifyStepParametersAfterCopy` | 复制后可修改步骤参数 |
| 23 | `CopyWorkflow_CommandIsEnabled_WhenStepsExist` | 有步骤时复制命令可用 |
| 24 | `CopyWorkflow_CommandIsDisabled_WhenNoSteps` | 无步骤时复制命令禁用 |

---

## 测试步骤类型参考

支持的步骤类型（共9种）：

| 类型 | 名称 | 描述 | 参数 |
|------|------|------|------|
| Delay | 延迟 | 等待指定毫秒数 | Delay, ContinueOnError |
| MessageBox | 消息框 | 显示一个消息框 | Message, ContinueOnError |
| ReadFile | 读取文件 | 读取文件内容 | FilePath, ContinueOnError |
| WriteFile | 写入文件 | 写入内容到文件 | FilePath, Content, ContinueOnError |
| CvFindDots | 圆点检测 | 使用OpenCV检测圆点 | ImagePath, CfgJson, PositionPath |
| PGSwitch | PG操作 | PG设备开关控制 | PGModel, Operation |
| GetData | 获取数据 | 获取图像数据 | Source, CameraModel, CameraId, ExposureTime, ImagePath |
| ImageProcess | 图像处理 | 执行图像处理算法 | AlgorithmName, ParamPath |
| WorkflowSequence | 复合流程 | 执行复合流程步骤 | PGModel, PGOperation, ImageName, DelayMs, IsAsync, SourceType, CameraModel, CameraId, ExposureTime, ImagePath, AlgorithmName, ContinueOnError |

---

## 运行测试

```bash
dotnet test
```

查看详细输出：
```bash
dotnet test --verbosity normal
```

仅运行特定测试类：
```bash
dotnet test --filter "FullyQualifiedName~WorkflowViewModelTests"
```
