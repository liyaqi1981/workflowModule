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
                var viewModel = new WorkflowViewModel();
                var window = new MainWindow(viewModel);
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
    public void MainWindow_Loaded_HasContentControl()
    {
        var tcs = new TaskCompletionSource<bool>();
        var thread = new Thread(() =>
        {
            try
            {
                var viewModel = new WorkflowViewModel();
                var window = new MainWindow(viewModel);
                var contentControl = window.Content as ContentControl;
                contentControl.Should().NotBeNull();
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
    public void MainWindow_DataContext_IsWorkflowViewModel()
    {
        var tcs = new TaskCompletionSource<bool>();
        var thread = new Thread(() =>
        {
            try
            {
                var viewModel = new WorkflowViewModel();
                var window = new MainWindow(viewModel);
                window.DataContext.Should().BeOfType<WorkflowViewModel>();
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
        var viewModel = new WorkflowViewModel();

        viewModel.Steps.Should().BeEmpty();
    }

    [Fact]
    public void MainWindowViewModel_InitialState_HasFourAvailableSteps()
    {
        var viewModel = new WorkflowViewModel();

        viewModel.AvailableSteps.Should().HaveCount(4);
    }

    [Fact]
    public void MainWindowViewModel_InitialState_IsNotExecuting()
    {
        var viewModel = new WorkflowViewModel();

        viewModel.IsExecuting.Should().BeFalse();
    }

    [Fact]
    public void MainWindowViewModel_InitialState_LogMessagesIsEmpty()
    {
        var viewModel = new WorkflowViewModel();

        viewModel.LogMessages.Should().BeEmpty();
    }

    [Fact]
    public void AddStepCommand_CanExecute_IsTrueInitially()
    {
        var viewModel = new WorkflowViewModel();

        var cmd = (Prism.Commands.DelegateCommand<StepDefinition>)viewModel.AddStepCommand;
        var definition = viewModel.AvailableSteps.First();
        cmd.CanExecute(definition).Should().BeTrue();
    }

    [Fact]
    public void StepDefinition_HasCorrectProperties()
    {
        var viewModel = new WorkflowViewModel();

        var delayStep = viewModel.AvailableSteps.First(s => s.Type == "Delay");
        delayStep.Name.Should().Be("延迟步骤");
        delayStep.Description.Should().Be("等待指定毫秒数");
        delayStep.ParameterNames.Should().Contain("Duration (ms)");

        var msgBoxStep = viewModel.AvailableSteps.First(s => s.Type == "MessageBox");
        msgBoxStep.Name.Should().Be("消息框步骤");
        msgBoxStep.Description.Should().Be("显示一个消息框");
        msgBoxStep.ParameterNames.Should().Contain("Message");

        var readFileStep = viewModel.AvailableSteps.First(s => s.Type == "ReadFile");
        readFileStep.Name.Should().Be("读取文件步骤");
        readFileStep.Description.Should().Be("读取文件内容");

        var writeFileStep = viewModel.AvailableSteps.First(s => s.Type == "WriteFile");
        writeFileStep.Name.Should().Be("写入文件步骤");
        writeFileStep.Description.Should().Be("写入内容到文件");
    }

    [Fact]
    public void MainWindow_ContainsWorkflowView()
    {
        var tcs = new TaskCompletionSource<bool>();
        var thread = new Thread(() =>
        {
            try
            {
                var viewModel = new WorkflowViewModel();
                var window = new MainWindow(viewModel);
                window.Show();
                var contentControl = ((ContentControl)window.Content);
                contentControl.Should().NotBeNull();
                var mainVm = (WorkflowViewModel)window.DataContext;
                mainVm.Should().NotBeNull();
                mainVm.Steps.Should().NotBeNull();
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