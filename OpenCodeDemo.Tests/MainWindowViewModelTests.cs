using FluentAssertions;
using OpenCodeDemo.Models;
using OpenCodeDemo.ViewModels;

namespace OpenCodeDemo.Tests;

public class MainWindowViewModelTests
{
    [Fact]
    public void AvailableSteps_LoadedWithThreeSteps()
    {
        var viewModel = new MainWindowViewModel();

        viewModel.AvailableSteps.Should().HaveCount(3);
        viewModel.AvailableSteps.Should().Contain(s => s.Type == "Delay");
        viewModel.AvailableSteps.Should().Contain(s => s.Type == "MessageBox");
        viewModel.AvailableSteps.Should().Contain(s => s.Type == "FileOperation");
    }

    [Fact]
    public void AddStep_WithValidDefinition_AddsStepToList()
    {
        var viewModel = new MainWindowViewModel();
        var definition = viewModel.AvailableSteps.First(d => d.Type == "Delay");

        viewModel.AddStepCommand.Execute(definition);

        viewModel.Steps.Should().HaveCount(1);
        viewModel.Steps[0].StepType.Should().Be("Delay");
        viewModel.Steps[0].Name.Should().Be("延迟步骤");
    }

    [Fact]
    public void AddStep_WithNullDefinition_DoesNotAddStep()
    {
        var viewModel = new MainWindowViewModel();

        viewModel.AddStepCommand.Execute(null);

        viewModel.Steps.Should().BeEmpty();
    }

    [Fact]
    public void RemoveStep_WithSelectedStep_RemovesFromList()
    {
        var viewModel = new MainWindowViewModel();
        var definition = viewModel.AvailableSteps.First();
        viewModel.AddStepCommand.Execute(definition);
        viewModel.SelectedStep = viewModel.Steps.First();

        viewModel.RemoveStepCommand.Execute(null);

        viewModel.Steps.Should().BeEmpty();
    }

    [Fact]
    public void RemoveStep_WithNoSelectedStep_DoesNothing()
    {
        var viewModel = new MainWindowViewModel();

        viewModel.RemoveStepCommand.Execute(null);

        viewModel.Steps.Should().BeEmpty();
    }

    [Fact]
    public void SelectedStep_AfterRemoval_SelectsLastRemainingStep()
    {
        var viewModel = new MainWindowViewModel();
        var def1 = viewModel.AvailableSteps.First(d => d.Type == "Delay");
        var def2 = viewModel.AvailableSteps.First(d => d.Type == "MessageBox");
        viewModel.AddStepCommand.Execute(def1);
        viewModel.AddStepCommand.Execute(def2);
        viewModel.SelectedStep = viewModel.Steps.First();

        viewModel.RemoveStepCommand.Execute(null);

        viewModel.SelectedStep.Should().NotBeNull();
        viewModel.SelectedStep!.StepType.Should().Be("MessageBox");
    }

    [Fact]
    public void ExecuteWorkflowCommand_CanExecute_WhenStepsExistAndNotExecuting()
    {
        var viewModel = new MainWindowViewModel();
        var definition = viewModel.AvailableSteps.First();
        viewModel.AddStepCommand.Execute(definition);

        var cmd = (Prism.Commands.DelegateCommand)viewModel.ExecuteWorkflowCommand;
        cmd.CanExecute().Should().BeTrue();
    }

    [Fact]
    public void ExecuteWorkflowCommand_CannotExecute_WhenNoSteps()
    {
        var viewModel = new MainWindowViewModel();

        var cmd = (Prism.Commands.DelegateCommand)viewModel.ExecuteWorkflowCommand;
        cmd.CanExecute().Should().BeFalse();
    }

    [Fact]
    public void ExecuteWorkflowCommand_CannotExecute_WhenExecuting()
    {
        var viewModel = new MainWindowViewModel();
        var definition = viewModel.AvailableSteps.First();
        viewModel.AddStepCommand.Execute(definition);
        viewModel.IsExecuting = true;

        var cmd = (Prism.Commands.DelegateCommand)viewModel.ExecuteWorkflowCommand;
        cmd.CanExecute().Should().BeFalse();
    }

    [Fact]
    public void AddStep_SetsSelectedStepToNewlyAddedStep()
    {
        var viewModel = new MainWindowViewModel();
        var definition = viewModel.AvailableSteps.First(d => d.Type == "FileOperation");

        viewModel.AddStepCommand.Execute(definition);

        viewModel.SelectedStep.Should().NotBeNull();
        viewModel.SelectedStep!.StepType.Should().Be("FileOperation");
    }

    [Fact]
    public void AddStep_CreatesCorrectParameters_ForDelayStep()
    {
        var viewModel = new MainWindowViewModel();
        var definition = viewModel.AvailableSteps.First(d => d.Type == "Delay");

        viewModel.AddStepCommand.Execute(definition);

        var step = viewModel.Steps.First();
        step.Parameters.Should().HaveCount(1);
        step.Parameters[0].Name.Should().Be("Duration (ms)");
    }

    [Fact]
    public void AddStep_CreatesCorrectParameters_ForFileOperationStep()
    {
        var viewModel = new MainWindowViewModel();
        var definition = viewModel.AvailableSteps.First(d => d.Type == "FileOperation");

        viewModel.AddStepCommand.Execute(definition);

        var step = viewModel.Steps.First();
        step.Parameters.Should().HaveCount(3);
        step.Parameters.Select(p => p.Name).Should().Contain("File Path");
        step.Parameters.Select(p => p.Name).Should().Contain("Content");
        step.Parameters.Select(p => p.Name).Should().Contain("Operation");
    }
}