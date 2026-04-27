# 架构设计

## 整体架构

OpenCodeDemo 采用 MVVM 架构，使用 Prism.Unity 作为 DI 容器和模块化框架。

```
┌─────────────────────────────────────────────────────────────┐
│                         Views                                │
│  MainWindow.xaml → WorkflowView.xaml → DynamicPropertyPanel │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                       ViewModels                             │
│              WorkflowViewModel (主视图模型)                   │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                        Services                              │
│  WorkflowService │ LogService │ WorkflowRepository          │
│  ServiceRegistry │ ImageDataStore │ AppConfig               │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                   Steps (步骤执行器)                          │
│  StepExecutorRegistry → IStepExecutor (9种实现)              │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                      外部服务/设备                            │
│  SimPGService │ SimCameraService │ SimAlgorithmService      │
│  CvOledService (原生 cvOled.dll)                            │
└─────────────────────────────────────────────────────────────┘
```

## 设计模式

### 1. MVVM 模式
- 继承 `BindableBase` 实现属性变更通知
- 使用 `DelegateCommand` 实现命令绑定
- `INotifyPropertyChanged` 实现 UI 响应式更新

### 2. 依赖注入
Prism.Unity 容器配置：
```csharp
container.RegisterInstance<ILogService>(logService);
container.RegisterInstance<IServiceRegistry>(registry);
container.RegisterSingleton<IWorkflowService, WorkflowService>();
```

### 3. 注册表模式
- `ServiceRegistry`: 管理 PG/Camera/Algorithm 服务实例
- `StepExecutorRegistry`: 通过反射发现并注册所有步骤执行器

### 4. 工厂模式
- `StepConfigFactory`: 根据步骤类型创建/更新配置

### 5. 单例模式
- `ImageDataStore`: 单例图像数据存储
- `ServiceLocator`: 静态服务定位器

### 6. Appender 模式
日志系统采用 Appender 模式实现关注点分离：
- `ILogger`: 轻量级日志接口，业务代码使用
- `LogService`: 实现 `ILogger`，管理 appenders，调用 log4net
- `ILogAppender`: 日志追加器接口
- `MemoryAppender`: 内存追加器，UI 绑定获取日志条目

```
业务代码 → ILogger → LogService → [MemoryAppender, FileAppender, ...]
                           ↓
                     log4net (文件滚动)
```

## 入口点链

```
App.xaml.cs (PrismApplication)
  → CreateShell() → MainWindow
  → RegisterTypes() → DI容器配置
MainWindow → WorkflowView
WorkflowView → DataContext = WorkflowViewModel
WorkflowViewModel
  → IWorkflowService
  → ILogService
  → IWorkflowRepository
```

## 服务依赖图

```
WorkflowViewModel
  ├── IWorkflowService (WorkflowService)
  │     └── StepExecutorRegistry
  │           ├── IStepExecutor (9种实现)
  │           ├── IServiceRegistry
  │           │     ├── IPGService (SimPGService)
  │           │     ├── ICameraService (SimCameraService)
  │           │     └── IAlgorithmService
  │           └── ILogger
  ├── ILogService
  ├── ILogAppender (MemoryAppender) ← UI绑定
  └── IWorkflowRepository
        └── SQLite
```
