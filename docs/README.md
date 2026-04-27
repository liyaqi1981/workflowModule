# OpenCodeDemo 文档

## 概述

OpenCodeDemo 是一个基于 .NET 9.0 + WPF 的工作流编排应用程序，用于创建、管理和执行多步骤工作流。

## 技术栈

- **框架**: .NET 9.0-windows (x64), WPF + MVVM (Prism.Unity 9.0.537)
- **图像处理**: OpenCvSharp4 4.9.0
- **数据库**: Microsoft.Data.Sqlite 10.0.7 + SqlSugar ORM
- **UI组件**: Extended.Wpf.Toolkit 4.6.1
- **测试**: xUnit + FluentAssertions + Moq

## 目录结构

```
OpenCodeDemo/
├── App.xaml.cs              # 应用入口，Prism引导程序
├── Services/                 # 服务层
│   ├── ServiceRegistry.cs    # 服务注册中心
│   ├── ServiceLocator.cs     # 静态服务定位器
│   ├── WorkflowService.cs    # 工作流执行服务
│   ├── WorkflowRepository.cs  # SQLite持久化
│   ├── ImageDataStore.cs     # 图像数据存储
│   ├── LogService.cs         # 日志服务
│   └── AppConfig.cs          # INI配置管理
├── Steps/                    # 步骤模块
│   ├── Models/               # 数据模型
│   ├── Executors/            # 步骤执行器
│   └── Factory/              # 配置工厂
├── ViewModels/               # MVVM视图模型
├── Views/                    # WPF视图
├── Converters/               # 值转换器
└── Native/                   # 原生DLL互操作
```

## 核心文档

- [架构设计](architecture.md) - 系统架构与设计模式
- [工作流执行](workflow.md) - 工作流创建与执行流程
- [服务层](services.md) - 各服务详解
- [步骤配置](steps.md) - 步骤配置与执行器
