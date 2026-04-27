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

        var log = new LogService();
        var registry = new ServiceRegistry(log);
        var imageStore = new ImageDataStore();
        ServiceLocator.Initialize(registry, log);

        containerRegistry.RegisterInstance<ILogService>(log);
        containerRegistry.RegisterInstance<IServiceRegistry>(registry);
        containerRegistry.RegisterInstance<IImageDataStore>(imageStore);
        containerRegistry.RegisterInstance<IWorkflowRepository>(new WorkflowRepository());
        containerRegistry.RegisterSingleton<ICvOledService, CvOledService>();
        containerRegistry.RegisterSingleton<IWorkflowService, WorkflowService>();
        containerRegistry.RegisterSingleton<IWorkflowDialogService, WorkflowDialogService>();
        containerRegistry.RegisterSingleton<WorkflowViewModel>();
    }
}