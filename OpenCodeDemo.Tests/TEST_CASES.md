# 测试用例文档

本文档列出所有测试用例，按测试类组织。

## 测试统计

- **测试类数量**: 10
- **测试用例总数**: 163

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
| 1 | `GetAvailableSteps_ReturnsEightStepTypes` | 返回9种步骤类型 |
| 2 | `ExecuteStepAsync_DelayStep_ReturnsTrue` | 延迟步骤执行成功返回true |
| 3 | `ExecuteWorkflowAsync_MultipleSteps_ExecutesInOrder` | 多步骤按顺序执行 |
| 4 | `ExecuteStepAsync_UnknownStepType_ReturnsFalse` | 未知步骤类型返回false |
| 5 | `ExecuteStepAsync_DelayStep_RespectsDuration` | 延迟步骤遵守设定的延迟时间 |
| 6 | `GetAvailableSteps_ContainsCorrectParameterNames` | 各步骤类型包含正确的参数名 |

---

## 4. MainWindowUITests (12 个测试)

MainWindow UI测试

| # | 测试名称 | 描述 |
|---|----------|------|
| 1 | `MainWindow_Loaded_HasCorrectTitle` | 窗口标题正确 |
| 2 | `MainWindow_Loaded_HasContentControl` | 窗口包含ContentControl |
| 3 | `MainWindow_DataContext_IsWorkflowViewModel` | DataContext类型为WorkflowViewModel |
| 4 | `MainWindowViewModel_InitialState_HasNoSteps` | 初始状态无步骤 |
| 5 | `MainWindowViewModel_InitialState_HasEightAvailableSteps` | 初始状态有9个可用步骤 |
| 6 | `MainWindowViewModel_InitialState_IsNotExecuting` | 初始状态未执行 |
| 7 | `MainWindowViewModel_InitialState_LogMessagesIsEmpty` | 初始日志为空 |
| 8 | `AddStepCommand_CanExecute_IsTrueInitially` | AddStepCommand初始可执行 |
| 9 | `StepDefinition_HasCorrectProperties` | StepDefinition具有正确的属性 |
| 10 | `MainWindow_ContainsWorkflowView` | 窗口包含WorkflowView |
| 11 | `WorkflowStep_DefaultValues_AreCorrect` | WorkflowStep默认值正确 |
| 12 | `StepParameter_DefaultValues_AreCorrect` | StepParameter默认值正确 |

---

## 5. WorkflowViewModelTests (24 个测试)

WorkflowViewModel 视图模型测试

### 5.1 步骤加载测试 (1)

| # | 测试名称 | 描述 |
|---|----------|------|
| 1 | `AvailableSteps_LoadedWithEightSteps` | 加载9种步骤类型 |

### 5.2 添加步骤测试 (7)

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

### 5.4 执行命令测试 (3)

| # | 测试名称 | 描述 |
|---|----------|------|
| 12 | `ExecuteWorkflowCommand_CanExecute_WhenStepsExistAndNotExecuting` | 有步骤且未执行时可执行 |
| 13 | `ExecuteWorkflowCommand_CannotExecute_WhenNoSteps` | 无步骤时不可执行 |
| 14 | `ExecuteWorkflowCommand_CannotExecute_WhenExecuting` | 执行中时不可执行 |

### 5.5 保存/加载测试 (3)

| # | 测试名称 | 描述 |
|---|----------|------|
| 15 | `SaveAndLoadWorkflow_PreservesAllStepData` | 保存和加载保留所有步骤数据 |
| 16 | `LoadWorkflow_RecoversMultipleStepTypes` | 加载恢复多种步骤类型 |
| 17 | `SaveWorkflow_ExcludesConfigProperty` | 保存时排除Config属性 |

### 5.6 复制流程测试 (7)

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

## 6. ConverterTests (38 个测试)

所有转换器的综合测试

### 6.1 StepStatusToColorConverterTests (6 个)

| # | 测试名称 | 描述 |
|---|----------|------|
| 1 | `Convert_SuccessStatus_ReturnsGreenBrush` | Success返回绿色 |
| 2 | `Convert_ErrorStatus_ReturnsOrangeBrush` | Error返回橙色 |
| 3 | `Convert_RunningStatus_ReturnsDodgerBlueBrush` | Running返回蓝色 |
| 4 | `Convert_NoneStatus_ReturnsTransparentBrush` | None返回透明 |
| 5 | `Convert_NonStepStatusValue_ReturnsTransparentBrush` | 非StepStatus值返回透明 |
| 6 | `Convert_NullValue_ReturnsTransparentBrush` | null值返回透明 |

### 6.2 StepStatusToTextConverterTests (6 个)

| # | 测试名称 | 描述 |
|---|----------|------|
| 7 | `Convert_SuccessStatus_ReturnsOK` | Success返回"OK" |
| 8 | `Convert_ErrorStatus_ReturnsNG` | Error返回"NG" |
| 9 | `Convert_RunningStatus_ReturnsDots` | Running返回"..." |
| 10 | `Convert_NoneStatus_ReturnsEmptyString` | None返回空字符串 |
| 11 | `Convert_NonStepStatusValue_ReturnsEmptyString` | 非StepStatus值返回空字符串 |
| 12 | `Convert_NullValue_ReturnsEmptyString` | null值返回空字符串 |

### 6.3 LogLevelToColorConverterTests (6 个)

| # | 测试名称 | 描述 |
|---|----------|------|
| 13 | `Convert_ErrorLevel_ReturnsRedBrush` | ERROR返回红色 |
| 14 | `Convert_WarningLevel_ReturnsOrangeBrush` | WARNING返回橙色 |
| 15 | `Convert_InfoLevel_ReturnsBlackBrush` | INFO返回黑色 |
| 16 | `Convert_DebugLevel_ReturnsGrayBrush` | DEBUG返回灰色 |
| 17 | `Convert_NonLogLevelValue_ReturnsBlackBrush` | 非LogLevel值返回黑色 |
| 18 | `Convert_NullValue_ReturnsBlackBrush` | null值返回黑色 |

### 6.4 StepStatusToVisibilityConverterTests (6 个)

| # | 测试名称 | 描述 |
|---|----------|------|
| 19 | `Convert_NoneStatus_ReturnsCollapsed` | None返回Collapsed |
| 20 | `Convert_SuccessStatus_ReturnsVisible` | Success返回Visible |
| 21 | `Convert_ErrorStatus_ReturnsVisible` | Error返回Visible |
| 22 | `Convert_RunningStatus_ReturnsVisible` | Running返回Visible |
| 23 | `Convert_NonStepStatusValue_ReturnsCollapsed` | 非StepStatus值返回Collapsed |
| 24 | `Convert_NullValue_ReturnsCollapsed` | null值返回Collapsed |

### 6.5 DoubleToVisibilityConverterTests (5 个)

| # | 测试名称 | 描述 |
|---|----------|------|
| 25 | `Convert_PositiveDouble_ReturnsVisible` | 正数返回Visible |
| 26 | `Convert_Zero_ReturnsCollapsed` | 零返回Collapsed |
| 27 | `Convert_NegativeDouble_ReturnsCollapsed` | 负数返回Collapsed |
| 28 | `Convert_NonDoubleValue_ReturnsCollapsed` | 非double值返回Collapsed |
| 29 | `Convert_NullValue_ReturnsCollapsed` | null值返回Collapsed |

### 6.6 NullToVisibilityConverterTests (6 个)

| # | 测试名称 | 描述 |
|---|----------|------|
| 30 | `Convert_NullValue_ReturnsCollapsed` | null返回Collapsed |
| 31 | `Convert_NonNullValue_ReturnsVisible` | 非null返回Visible |
| 32 | `Convert_NullValue_WithInvertParameter_ReturnsVisible` | null+Invert返回Visible |
| 33 | `Convert_NonNullValue_WithInvertParameter_ReturnsCollapsed` | 非null+Invert返回Collapsed |
| 34 | `Convert_Zero_ReturnsVisible` | 零返回Visible |
| 35 | `Convert_EmptyString_ReturnsVisible` | 空字符串返回Visible |

### 6.7 BoolToVisibilityConverterTests (4 个)

| # | 测试名称 | 描述 |
|---|----------|------|
| 36 | `Convert_TrueValue_ReturnsVisible` | true返回Visible |
| 37 | `Convert_FalseValue_ReturnsCollapsed` | false返回Collapsed |
| 38 | `Convert_NonBoolValue_ReturnsCollapsed` | 非bool值返回Collapsed |
| 39 | `Convert_NullValue_ReturnsCollapsed` | null值返回Collapsed |

---

## 7. ServiceTests (25 个测试)

### 7.1 ImageDataStoreTests (8 个)

| # | 测试名称 | 描述 |
|---|----------|------|
| 1 | `Store_WithValidImage_StoresData` | 存储有效图像数据 |
| 2 | `Store_WithNullImage_RemovesEntry` | 存储null移除条目 |
| 3 | `Get_WithNonExistentKey_ReturnsNull` | 获取不存在的键返回null |
| 4 | `GetStepIds_ReturnsAllStoredKeys` | 返回所有存储的键 |
| 5 | `GetStepIdsByType_FiltersCorrectly` | 按类型过滤正确 |
| 6 | `GetStepIdsByType_WithMultipleTypes_ReturnsMatching` | 多类型过滤返回匹配的 |
| 7 | `Clear_RemovesAllEntries` | Clear移除所有条目 |
| 8 | `Store_OverwritesExistingData` | 存储覆盖现有数据 |

### 7.2 ImageDataTests (5 个)

| # | 测试名称 | 描述 |
|---|----------|------|
| 9 | `ToMat_WithEmptyData_ReturnsEmptyMat` | 空数据返回空Mat |
| 10 | `ToMat_WithNullData_ReturnsEmptyMat` | null数据返回空Mat |

### 7.3 ServiceRegistryTests (9 个)

| # | 测试名称 | 描述 |
|---|----------|------|
| 11 | `GetPGService_WithValidModel_ReturnsService` | 获取有效PG服务 |
| 12 | `GetPGService_WithUnknownModel_ReturnsFirstService` | 获取未知PG服务返回第一个 |
| 13 | `GetCameraService_WithValidModel_ReturnsService` | 获取有效相机服务 |
| 14 | `GetCameraService_WithUnknownModel_ReturnsFirstService` | 获取未知相机服务返回第一个 |
| 15 | `GetAlgorithmService_WithValidName_ReturnsService` | 获取有效算法服务 |
| 16 | `GetAlgorithmService_WithUnknownName_ReturnsFirstService` | 获取未知算法服务返回第一个 |
| 17 | `GetAvailablePGModels_ReturnsAllModels` | 返回所有PG模型 |
| 18 | `GetAvailableCameraModels_ReturnsAllModels` | 返回所有相机模型 |
| 19 | `GetAvailableAlgorithms_ReturnsAllAlgorithms` | 返回所有算法 |

---

## 8. StepConfigTests (34 个测试)

### 8.1 StepConfigFactoryTests (11 个)

| # | 测试名称 | 描述 |
|---|----------|------|
| 1 | `CreateDefaultConfig_WithDelayStepType_ReturnsDelayConfig` | 创建Delay配置 |
| 2 | `CreateDefaultConfig_WithMessageBoxStepType_ReturnsMessageBoxConfig` | 创建MessageBox配置 |
| 3 | `CreateDefaultConfig_WithReadFileStepType_ReturnsReadFileConfig` | 创建ReadFile配置 |
| 4 | `CreateDefaultConfig_WithWriteFileStepType_ReturnsWriteFileConfig` | 创建WriteFile配置 |
| 5 | `CreateDefaultConfig_WithCvFindDotsStepType_ReturnsCvFindDotsConfig` | 创建CvFindDots配置 |
| 6 | `CreateDefaultConfig_WithPGSwitchStepType_ReturnsPGSwitchConfig` | 创建PGSwitch配置 |
| 7 | `CreateDefaultConfig_WithGetDataStepType_ReturnsGetDataConfig` | 创建GetData配置 |
| 8 | `CreateDefaultConfig_WithImageProcessStepType_ReturnsImageProcessConfig` | 创建ImageProcess配置 |
| 9 | `CreateDefaultConfig_WithWorkflowSequenceStepType_ReturnsWorkflowSequenceConfig` | 创建WorkflowSequence配置 |
| 10 | `CreateDefaultConfig_WithUnknownStepType_ThrowsNotSupportedException` | 未知类型抛出异常 |
| 11 | `CreateConfig_WithStepWithNullConfig_CreatesConfigFromParameters` | 从参数创建配置 |
| 12 | `CreateConfig_WithStepWithExistingConfig_CopiesConfig` | 复制现有配置 |
| 13 | `UpdateStepFromConfig_UpdatesStepParameters` | 更新步骤参数 |
| 14 | `UpdateStepFromConfig_UpdatesExistingParameterValues` | 更新现有参数值 |
| 15 | `CreateDefaultConfig_DelayConfig_HasDefaultDelayOf1000` | Delay默认值为1000 |
| 16 | `CreateDefaultConfig_WorkflowSequenceConfig_HasCorrectDefaults` | WorkflowSequence默认配置正确 |

### 8.2 StepConfigModelTests (22 个)

| # | 测试名称 | 描述 |
|---|----------|------|
| 17 | `DelayStepConfig_DefaultValues` | DelayStepConfig默认值 |
| 18 | `MessageBoxStepConfig_DefaultValues` | MessageBoxStepConfig默认值 |
| 19 | `ReadFileStepConfig_DefaultValues` | ReadFileStepConfig默认值 |
| 20 | `WriteFileStepConfig_DefaultValues` | WriteFileStepConfig默认值 |
| 21 | `CvFindDotsStepConfig_DefaultValues` | CvFindDotsStepConfig默认值 |
| 22 | `PGSwitchStepConfig_DefaultValues` | PGSwitchStepConfig默认值 |
| 23 | `GetDataStepConfig_DefaultValues` | GetDataStepConfig默认值 |
| 24 | `GetDataStepConfig_GetSourceTypeEnum_ReturnsCorrectEnum` | GetSourceTypeEnum返回正确枚举 |
| 25 | `ImageProcessStepConfig_DefaultValues` | ImageProcessStepConfig默认值 |
| 26 | `WorkflowSequenceStepConfig_DefaultValues` | WorkflowSequenceStepConfig默认值 |
| 27 | `WorkflowSequenceStepConfig_HelperMethods` | WorkflowSequence辅助方法 |
| 28 | `StepConfigBase_ContinueOnError_DefaultIsTrue` | ContinueOnError默认为True |
| 29 | `StepConfigBase_ContinueOnError_CanBeSetToFalse` | ContinueOnError可设置为False |
| 30 | `StepConfigBase_PropertyChanged_RaisesEvent` | PropertyChanged事件触发 |

---

## 9. StepExecutorTests (28 个测试)

### 9.1 DelayStepExecutorTests (4 个)

| # | 测试名称 | 描述 |
|---|----------|------|
| 1 | `ExecuteAsync_WithValidDelay_ReturnsTrue` | 有效延迟返回true |
| 2 | `ExecuteAsync_WithMissingDelayParameter_UsesDefault1000` | 缺少延迟参数使用默认值1000 |
| 3 | `ExecuteAsync_WithInvalidDelayValue_UsesDefault1000` | 无效延迟值使用默认值1000 |
| 4 | `ExecuteAsync_WithZeroDelay_CompletesImmediately` | 零延迟立即完成 |

### 9.2 ReadFileStepExecutorTests (4 个)

| # | 测试名称 | 描述 |
|---|----------|------|
| 5 | `ExecuteAsync_WithExistingFile_ReturnsTrue` | 文件存在返回true |
| 6 | `ExecuteAsync_WithNonExistentFile_ReturnsFalse` | 文件不存在返回false |
| 7 | `ExecuteAsync_WithEmptyPath_ReturnsFalse` | 空路径返回false |
| 8 | `ExecuteAsync_WithMissingFilePathParameter_ReturnsFalse` | 缺少FilePath参数返回false |

### 9.3 WriteFileStepExecutorTests (4 个)

| # | 测试名称 | 描述 |
|---|----------|------|
| 9 | `ExecuteAsync_WithValidPath_ReturnsTrue` | 有效路径返回true |
| 10 | `ExecuteAsync_WithMissingContent_UsesEmptyString` | 缺少内容使用空字符串 |
| 11 | `ExecuteAsync_WithEmptyPath_CreatesEmptyFile` | 空路径创建空文件 |
| 12 | `ExecuteAsync_WithInvalidPath_ReturnsFalse` | 无效路径返回false |

### 9.4 PGSwitchStepExecutorTests (8 个)

| # | 测试名称 | 描述 |
|---|----------|------|
| 13 | `ExecuteAsync_WithPowerOnOperation_ReturnsTrue` | PowerOn操作返回true |
| 14 | `ExecuteAsync_WithPowerOffOperation_ReturnsTrue` | PowerOff操作返回true |
| 15 | `ExecuteAsync_WithCutTopImageOperation_ReturnsTrue` | CutTopImage操作返回true |
| 16 | `ExecuteAsync_WithCutBottomImageOperation_ReturnsTrue` | CutBottomImage操作返回true |
| 17 | `ExecuteAsync_WithCutImageByNameOperation_ReturnsTrue` | CutImageByName操作返回true |
| 18 | `ExecuteAsync_WithBypassOperation_ReturnsTrue` | Bypass操作返回true |
| 19 | `ExecuteAsync_WithUnknownOperation_ReturnsFalse` | 未知操作返回false |
| 20 | `ExecuteAsync_WithNullConfig_ReturnsFalse` | null配置返回false |

### 9.5 StepExecutorRegistryTests (3 个)

| # | 测试名称 | 描述 |
|---|----------|------|
| 21 | `GetExecutor_WithValidStepType_ReturnsExecutor` | 获取有效步骤类型的执行器 |
| 22 | `GetExecutor_WithUnknownStepType_ReturnsNull` | 获取未知步骤类型返回null |
| 23 | `GetConfigType_WithUnknownStepType_ReturnsNull` | 获取未知步骤类型配置返回null |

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

仅运行特定测试：
```bash
dotnet test --filter "FullyQualifiedName~ExecuteAsync_WithValidDelay"
```
