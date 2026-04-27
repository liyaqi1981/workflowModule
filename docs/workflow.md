# 工作流执行

## 工作流创建流程

1. 用户选择"新增流程"或从下拉列表加载已有工作流
2. 输入工作流名称和描述
3. 从下拉列表选择步骤类型，点击"添加步骤"
4. `WorkflowViewModel.AddStep()` 创建 `WorkflowStep`
5. `StepConfigFactory.CreateDefaultConfig()` 创建对应配置
6. 选中步骤后在右侧面板配置属性
7. `DynamicPropertyPanel` 根据配置类属性自动生成编辑控件

## 工作流执行流程

```
用户点击"执行流程"
    ↓
WorkflowViewModel.ExecuteWorkflowAsync()
    ↓
遍历所有步骤
    ↓
WorkflowService.ExecuteStepAsync()
    ↓
StepExecutorRegistry.GetExecutor(stepType)
    ↓
Executor.ExecuteAsync()
    ├─ 转换 Config 为具体配置类型
    ├─ 调用服务 (PG/Camera/Algorithm)
    ├─ 结果存入 ImageDataStore
    └─ 通过 progressCallback 报告进度
    ↓
更新步骤状态 (Running → Success/Error)
    ↓
如果 ContinueOnError=false 且失败，停止执行
```

## 图像数据流

```
GetDataStepExecutor / WorkflowSequenceStepExecutor
         ↓
    ImageDataStore (键: "{stepIndex + 1}. {stepName}")
         ↓
ImageProcessStepExecutor / GetDataStepExecutor (PreviousStep)
```

## 数据持久化

| 操作 | 路径 |
|------|------|
| 保存 | WorkflowViewModel → WorkflowRepository → SQLite |
| 加载 | WorkflowRepository → JSON反序列化 → Workflow.Steps |
| 导出 | 序列化为JSON文件 (SaveFileDialog) |
| 导入 | 从JSON文件反序列化 (OpenFileDialog) |

## 步骤类型

| 类型 | 执行器 | 功能 |
|------|--------|------|
| Delay | DelayStepExecutor | 延迟等待 |
| MessageBox | MessageBoxStepExecutor | 显示消息框 |
| ReadFile | ReadFileStepExecutor | 读取文件 |
| WriteFile | WriteFileStepExecutor | 写入文件 |
| CvFindDots | CvFindDotsStepExecutor | 调用原生 findDotsArrayImp |
| PGSwitch | PGSwitchStepExecutor | PG设备操作 |
| GetData | GetDataStepExecutor | 获取图像数据 |
| ImageProcess | ImageProcessStepExecutor | 执行图像算法 |
| WorkflowSequence | WorkflowSequenceStepExecutor | 组合序列 |
