using System.Windows;
using OpenCodeDemo.ViewModels;

namespace OpenCodeDemo.Views;

public partial class MainWindow : Window
{
    public MainWindow(WorkflowViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
