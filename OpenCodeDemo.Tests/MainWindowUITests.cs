using System.Windows;
using System.Windows.Controls;
using System.Threading;
using System.Windows.Threading;
using FluentAssertions;
using OpenCodeDemo.Views;
using OpenCodeDemo.ViewModels;
using OpenCodeDemo.Models;

namespace OpenCodeDemo.Tests;

public class MainWindowUITests
{
    [Fact]
    public void MainWindow_Loaded_HasCorrectTitle()
    {
        var tcs = new TaskCompletionSource<bool>();
        var thread = new Thread(() =>
        {
            try
            {
                var window = new MainWindow();
                window.Title.Should().Be("OpenCodeDemo - 流程编排与执行");
                tcs.SetResult(true);
            }
            catch (Exception ex)
            {
                tcs.SetException(ex);
            }
            finally
            {
                Dispatcher.CurrentDispatcher.InvokeShutdown();
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        tcs.Task.Wait();
    }

    [Fact]
    public void MainWindow_Loaded_HasMainGrid()
    {
        var tcs = new TaskCompletionSource<bool>();
        var thread = new Thread(() =>
        {
            try
            {
                var window = new MainWindow();
                var grid = window.Content as Grid;
                grid.Should().NotBeNull();
                tcs.SetResult(true);
            }
            catch (Exception ex)
            {
                tcs.SetException(ex);
            }
            finally
            {
                Dispatcher.CurrentDispatcher.InvokeShutdown();
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        tcs.Task.Wait();
    }

    [Fact]
    public void MainWindow_DataContext_IsMainWindowViewModel()
    {
        var tcs = new TaskCompletionSource<bool>();
        var thread = new Thread(() =>
        {
            try
            {
                var window = new MainWindow();
                window.DataContext.Should().BeOfType<MainWindowViewModel>();
                tcs.SetResult(true);
            }
            catch (Exception ex)
            {
                tcs.SetException(ex);
            }
            finally
            {
                Dispatcher.CurrentDispatcher.InvokeShutdown();
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        tcs.Task.Wait();
    }

    [Fact]
    public void MainWindowViewModel_InitialState_HasNoSteps()
    {
        var viewModel = new MainWindowViewModel();

        viewModel.Steps.Should().BeEmpty();
    }

    [Fact]
    public void MainWindowViewModel_InitialState_HasThreeAvailableSteps()
    {
        var viewModel = new MainWindowViewModel();

        viewModel.AvailableSteps.Should().HaveCount(3);
    }

    [Fact]
    public void MainWindowViewModel_InitialState_IsNotExecuting()
    {
        var viewModel = new MainWindowViewModel();

        viewModel.IsExecuting.Should().BeFalse();
    }

    [Fact]
    public void MainWindowViewModel_InitialState_LogMessagesIsEmpty()
    {
        var viewModel = new MainWindowViewModel();

        viewModel.LogMessages.Should().BeEmpty();
    }

    [Fact]
    public void AddStepCommand_CanExecute_IsTrueInitially()
    {
        var viewModel = new MainWindowViewModel();

        var cmd = (Prism.Commands.DelegateCommand<StepDefinition>)viewModel.AddStepCommand;
        var definition = viewModel.AvailableSteps.First();
        cmd.CanExecute(definition).Should().BeTrue();
    }

    [Fact]
    public void StepDefinition_HasCorrectProperties()
    {
        var viewModel = new MainWindowViewModel();

        var delayStep = viewModel.AvailableSteps.First(s => s.Type == "Delay");
        delayStep.Name.Should().Be("延迟步骤");
        delayStep.Description.Should().Be("等待指定毫秒数");
        delayStep.ParameterNames.Should().Contain("Duration (ms)");

        var msgBoxStep = viewModel.AvailableSteps.First(s => s.Type == "MessageBox");
        msgBoxStep.Name.Should().Be("消息框步骤");
        msgBoxStep.Description.Should().Be("显示一个消息框");
        msgBoxStep.ParameterNames.Should().Contain("Message");

        var fileOpStep = viewModel.AvailableSteps.First(s => s.Type == "FileOperation");
        fileOpStep.Name.Should().Be("文件操作步骤");
        fileOpStep.Description.Should().Be("读取或写入文件");
    }

    [Fact]
    public void MainWindow_ContainsRequiredControls()
    {
        var tcs = new TaskCompletionSource<bool>();
        var thread = new Thread(() =>
        {
            try
            {
                var window = new MainWindow();
                window.Show();
                var grid = ((Grid)window.Content);
                grid.Children.Count.Should().BeGreaterOrEqualTo(1);
                tcs.SetResult(true);
            }
            catch (Exception ex)
            {
                tcs.SetException(ex);
            }
            finally
            {
                Dispatcher.CurrentDispatcher.InvokeShutdown();
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        tcs.Task.Wait();
    }

    [Fact]
    public void WorkflowStep_DefaultValues_AreCorrect()
    {
        var step = new WorkflowStep();

        step.Id.Should().NotBeNullOrEmpty();
        step.Name.Should().BeEmpty();
        step.StepType.Should().BeEmpty();
        step.Description.Should().BeEmpty();
        step.Parameters.Should().NotBeNull();
    }

    [Fact]
    public void StepParameter_DefaultValues_AreCorrect()
    {
        var param = new StepParameter();

        param.Name.Should().BeEmpty();
        param.Value.Should().BeEmpty();
    }
}