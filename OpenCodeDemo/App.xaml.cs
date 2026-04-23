using Prism.Unity;
using Prism.Ioc;
using System.Windows;
using OpenCodeDemo.Views;
using OpenCodeDemo.ViewModels;
using OpenCodeDemo.Services;

namespace OpenCodeDemo;

public partial class App : PrismApplication
{
    protected override Window CreateShell()
    {
        return Container.Resolve<MainWindow>();
    }

    protected override void RegisterTypes(IContainerRegistry containerRegistry)
    {
        containerRegistry.RegisterSingleton<ILogService, LogService>();
        containerRegistry.RegisterSingleton<ICvOledService, CvOledService>();
        containerRegistry.RegisterSingleton<IWorkflowService, WorkflowService>();
        containerRegistry.RegisterSingleton<WorkflowViewModel>();
    }
}