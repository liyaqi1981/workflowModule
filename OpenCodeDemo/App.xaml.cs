using Prism.Unity;
using Prism.Ioc;
using System.Windows;
using System.Windows.Threading;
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
        try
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
        catch (Exception ex)
        {
            ShowErrorAndExit(ex);
        }
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        this.DispatcherUnhandledException += App_DispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
        TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;
    }

    private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        ShowErrorAndExit(e.Exception);
        e.Handled = true;
    }

    private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception ex)
        {
            ShowErrorAndExit(ex);
        }
    }

    private void TaskScheduler_UnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
    {
        ShowErrorAndExit(e.Exception);
        e.SetObserved();
    }

    private static void ShowErrorAndExit(Exception ex)
    {
        var message = ex.Message;
        if (ex.InnerException != null)
        {
            message = $"{ex.Message}\n\n内部错误: {ex.InnerException.Message}";
        }

        System.Windows.MessageBox.Show(
            $"应用程序发生错误:\n\n{message}\n\n程序将退出。",
            "错误",
            MessageBoxButton.OK,
            MessageBoxImage.Error);

        Environment.Exit(1);
    }
}