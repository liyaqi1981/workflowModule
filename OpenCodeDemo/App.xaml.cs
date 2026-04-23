using Prism.Unity;
using Prism.Ioc;
using System.Windows;
using OpenCodeDemo.Views;

namespace OpenCodeDemo;

public partial class App : PrismApplication
{
    protected override Window CreateShell()
    {
        return Container.Resolve<MainWindow>();
    }

    protected override void RegisterTypes(IContainerRegistry containerRegistry)
    {
    }
}