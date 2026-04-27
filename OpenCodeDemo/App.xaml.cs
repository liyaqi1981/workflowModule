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
        AppConfig.Load();

        var memoryAppender = new MemoryAppender();
        var logService = new LogService();
        logService.AddAppender(memoryAppender);

        var registry = new ServiceRegistry(logService);
        var imageStore = new ImageDataStore();
        ServiceLocator.Initialize(registry, logService);

        containerRegistry.RegisterInstance<ILogger>(logService);
        containerRegistry.RegisterInstance<ILogService>(logService);
        containerRegistry.RegisterInstance<ILogAppender>(memoryAppender);
        containerRegistry.RegisterInstance<IServiceRegistry>(registry);
        containerRegistry.RegisterInstance<IImageDataStore>(imageStore);
        containerRegistry.RegisterInstance<IWorkflowRepository>(new WorkflowRepository());
        containerRegistry.RegisterSingleton<ICvOledService, CvOledService>();
        containerRegistry.RegisterSingleton<IWorkflowService, WorkflowService>();
        containerRegistry.RegisterSingleton<IWorkflowDialogService, WorkflowDialogService>();
        containerRegistry.RegisterSingleton<WorkflowViewModel>();
    }
}
