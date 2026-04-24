using FluentAssertions;
using OpenCodeDemo.Steps.Models;
using OpenCodeDemo.ViewModels;
using OpenCodeDemo.Services;

namespace OpenCodeDemo.Tests;

public class WorkflowViewModelTests
{
    private WorkflowViewModel CreateViewModel()
    {
        var log = new LogService();
        var registry = new ServiceRegistry(log);
        ServiceLocator.Initialize(registry, log);
        return new WorkflowViewModel();
    }

    [Fact]
    public void AvailableSteps_LoadedWithEightSteps()
    {
        var viewModel = CreateViewModel();

        viewModel.AvailableSteps.Should().HaveCount(9);
        viewModel.AvailableSteps.Should().Contain(s => s.Type == "Delay");
        viewModel.AvailableSteps.Should().Contain(s => s.Type == "MessageBox");
        viewModel.AvailableSteps.Should().Contain(s => s.Type == "ReadFile");
        viewModel.AvailableSteps.Should().Contain(s => s.Type == "WriteFile");
        viewModel.AvailableSteps.Should().Contain(s => s.Type == "CvFindDots");
        viewModel.AvailableSteps.Should().Contain(s => s.Type == "PGSwitch");
        viewModel.AvailableSteps.Should().Contain(s => s.Type == "GetData");
        viewModel.AvailableSteps.Should().Contain(s => s.Type == "ImageProcess");
    }

    [Fact]
    public void AddStep_WithValidDefinition_AddsStepToList()
    {
        var viewModel = CreateViewModel();
        var definition = viewModel.AvailableSteps.First(d => d.Type == "Delay");

        viewModel.AddStepCommand.Execute(definition);

        viewModel.Steps.Should().HaveCount(1);
        viewModel.Steps[0].StepType.Should().Be("Delay");
        viewModel.Steps[0].Name.Should().Be("延迟");
    }

    [Fact]
    public void AddStep_WithNullDefinition_DoesNotAddStep()
    {
        var viewModel = CreateViewModel();

        viewModel.AddStepCommand.Execute(null);

        viewModel.Steps.Should().BeEmpty();
    }

    [Fact]
    public void RemoveStep_WithSelectedStep_RemovesFromList()
    {
        var viewModel = CreateViewModel();
        var definition = viewModel.AvailableSteps.First();
        viewModel.AddStepCommand.Execute(definition);
        viewModel.SelectedStep = viewModel.Steps.First();

        viewModel.RemoveStepCommand.Execute(null);

        viewModel.Steps.Should().BeEmpty();
    }

    [Fact]
    public void RemoveStep_WithNoSelectedStep_DoesNothing()
    {
        var viewModel = CreateViewModel();

        viewModel.RemoveStepCommand.Execute(null);

        viewModel.Steps.Should().BeEmpty();
    }

    [Fact]
    public void SelectedStep_AfterRemoval_SelectsLastRemainingStep()
    {
        var viewModel = CreateViewModel();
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
        var viewModel = CreateViewModel();
        var definition = viewModel.AvailableSteps.First();
        viewModel.AddStepCommand.Execute(definition);

        var cmd = (Prism.Commands.DelegateCommand)viewModel.ExecuteWorkflowCommand;
        cmd.CanExecute().Should().BeTrue();
    }

    [Fact]
    public void ExecuteWorkflowCommand_CannotExecute_WhenNoSteps()
    {
        var viewModel = CreateViewModel();

        var cmd = (Prism.Commands.DelegateCommand)viewModel.ExecuteWorkflowCommand;
        cmd.CanExecute().Should().BeFalse();
    }

    [Fact]
    public void ExecuteWorkflowCommand_CannotExecute_WhenExecuting()
    {
        var viewModel = CreateViewModel();
        var definition = viewModel.AvailableSteps.First();
        viewModel.AddStepCommand.Execute(definition);
        viewModel.IsExecuting = true;

        var cmd = (Prism.Commands.DelegateCommand)viewModel.ExecuteWorkflowCommand;
        cmd.CanExecute().Should().BeFalse();
    }

    [Fact]
    public void AddStep_SetsSelectedStepToNewlyAddedStep()
    {
        var viewModel = CreateViewModel();
        var definition = viewModel.AvailableSteps.First(d => d.Type == "WriteFile");

        viewModel.AddStepCommand.Execute(definition);

        viewModel.SelectedStep.Should().NotBeNull();
        viewModel.SelectedStep!.StepType.Should().Be("WriteFile");
    }

    [Fact]
    public void AddStep_CreatesCorrectParameters_ForDelayStep()
    {
        var viewModel = CreateViewModel();
        var definition = viewModel.AvailableSteps.First(d => d.Type == "Delay");

        viewModel.AddStepCommand.Execute(definition);

        var step = viewModel.Steps.First();
        step.Parameters.Should().HaveCount(1);
        step.Parameters[0].Name.Should().Be("Delay");
    }

    [Fact]
    public void AddStep_CreatesCorrectParameters_ForReadFileStep()
    {
        var viewModel = CreateViewModel();
        var definition = viewModel.AvailableSteps.First(d => d.Type == "ReadFile");

        viewModel.AddStepCommand.Execute(definition);

        var step = viewModel.Steps.First();
        step.Parameters.Should().HaveCount(1);
        step.Parameters[0].Name.Should().Be("FilePath");
    }

    [Fact]
    public void AddStep_CreatesCorrectParameters_ForWriteFileStep()
    {
        var viewModel = CreateViewModel();
        var definition = viewModel.AvailableSteps.First(d => d.Type == "WriteFile");

        viewModel.AddStepCommand.Execute(definition);

        var step = viewModel.Steps.First();
        step.Parameters.Should().HaveCount(2);
        step.Parameters.Select(p => p.Name).Should().Contain("FilePath");
        step.Parameters.Select(p => p.Name).Should().Contain("Content");
    }
}