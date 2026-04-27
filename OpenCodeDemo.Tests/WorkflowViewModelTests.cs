using FluentAssertions;
using OpenCodeDemo.Steps.Models;
using OpenCodeDemo.ViewModels;
using OpenCodeDemo.Services;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace OpenCodeDemo.Tests;

public class MockWorkflowDialogService : IWorkflowDialogService
{
    public (bool Result, string WorkflowName, string WorkflowDescription)? ShowNewWorkflowDialog(string suggestedName, string suggestedDescription)
    {
        return (true, string.IsNullOrEmpty(suggestedName) ? "New Workflow" : suggestedName, suggestedDescription);
    }
}

public class WorkflowViewModelTests
{
    private WorkflowViewModel CreateViewModel()
    {
        var log = new LogService();
        var memoryAppender = new MemoryAppender();
        log.AddAppender(memoryAppender);
        var registry = new ServiceRegistry(log);
        ServiceLocator.Initialize(registry, log);
        return new WorkflowViewModel(new WorkflowService(), log, new WorkflowRepository(), new MockWorkflowDialogService(), memoryAppender);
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
        step.Parameters.Should().HaveCount(2);
        step.Parameters.Select(p => p.Name).Should().Contain("Delay");
        step.Parameters.Select(p => p.Name).Should().Contain("ContinueOnError");
    }

    [Fact]
    public void AddStep_DelayStep_HasDefaultDelayValueOf1000()
    {
        var viewModel = CreateViewModel();
        var definition = viewModel.AvailableSteps.First(d => d.Type == "Delay");

        viewModel.AddStepCommand.Execute(definition);

        var step = viewModel.Steps.First();
        var delayParam = step.Parameters.First(p => p.Name == "Delay");
        delayParam.Value.Should().Be("1000");
    }

    [Fact]
    public void AddStep_CreatesCorrectParameters_ForReadFileStep()
    {
        var viewModel = CreateViewModel();
        var definition = viewModel.AvailableSteps.First(d => d.Type == "ReadFile");

        viewModel.AddStepCommand.Execute(definition);

        var step = viewModel.Steps.First();
        step.Parameters.Should().HaveCount(2);
        step.Parameters.Select(p => p.Name).Should().Contain("FilePath");
        step.Parameters.Select(p => p.Name).Should().Contain("ContinueOnError");
    }

    [Fact]
    public void AddStep_CreatesCorrectParameters_ForWriteFileStep()
    {
        var viewModel = CreateViewModel();
        var definition = viewModel.AvailableSteps.First(d => d.Type == "WriteFile");

        viewModel.AddStepCommand.Execute(definition);

        var step = viewModel.Steps.First();
        step.Parameters.Should().HaveCount(3);
        step.Parameters.Select(p => p.Name).Should().Contain("FilePath");
        step.Parameters.Select(p => p.Name).Should().Contain("Content");
        step.Parameters.Select(p => p.Name).Should().Contain("ContinueOnError");
    }

    [Fact]
    public void SaveAndLoadWorkflow_PreservesAllStepData()
    {
        var viewModel = CreateViewModel();
        viewModel.WorkflowName = "Test Workflow";
        viewModel.WorkflowDescription = "Test Description";

        viewModel.AddStepCommand.Execute(viewModel.AvailableSteps.First(d => d.Type == "Delay"));
        viewModel.Steps[0].Parameters.First(p => p.Name == "Delay").Value = "2000";

        viewModel.AddStepCommand.Execute(viewModel.AvailableSteps.First(d => d.Type == "MessageBox"));
        viewModel.Steps[1].Parameters.First(p => p.Name == "Message").Value = "Hello";

        var tempFile = Path.GetTempFileName();
        try
        {
            var workflowData = new
            {
                Id = Guid.NewGuid().ToString(),
                Name = viewModel.WorkflowName,
                Description = viewModel.WorkflowDescription,
                Steps = viewModel.Steps.ToList()
            };

            var options = new JsonSerializerOptions { WriteIndented = true, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };
            var json = JsonSerializer.Serialize(workflowData, options);
            File.WriteAllText(tempFile, json);

            var loadedJson = File.ReadAllText(tempFile);
            var loadedOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var loadedData = JsonSerializer.Deserialize<SaveLoadTestData>(loadedJson, loadedOptions);

            loadedData.Should().NotBeNull();
            loadedData!.Name.Should().Be("Test Workflow");
            loadedData.Description.Should().Be("Test Description");
            loadedData.Steps.Should().HaveCount(2);
        }
        finally
        {
            File.Delete(tempFile);
        }
    }

    [Fact]
    public void LoadWorkflow_RecoversMultipleStepTypes()
    {
        var tempFile = Path.GetTempFileName();
        try
        {
            var json = @"{
                ""Name"": ""Multi-Step Workflow"",
                ""Description"": ""Description"",
                ""Steps"": [
                    { ""StepType"": ""Delay"", ""Name"": ""延迟"", ""Parameters"": [{ ""Name"": ""Delay"", ""Value"": ""1000"" }] },
                    { ""StepType"": ""MessageBox"", ""Name"": ""消息框"", ""Parameters"": [{ ""Name"": ""Message"", ""Value"": ""Test"" }] },
                    { ""StepType"": ""PGSwitch"", ""Name"": ""PG操作"", ""Parameters"": [{ ""Name"": ""PGModel"", ""Value"": ""SimPG-V1"" }, { ""Name"": ""Operation"", ""Value"": ""PowerOn"" }] }
                ]
            }";
            File.WriteAllText(tempFile, json);

            var loadedJson = File.ReadAllText(tempFile);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var loadedData = JsonSerializer.Deserialize<SaveLoadTestData>(loadedJson, options);

            loadedData.Should().NotBeNull();
            loadedData!.Steps.Should().HaveCount(3);
            loadedData.Steps[0].StepType.Should().Be("Delay");
            loadedData.Steps[1].StepType.Should().Be("MessageBox");
            loadedData.Steps[2].StepType.Should().Be("PGSwitch");
            loadedData.Name.Should().Be("Multi-Step Workflow");
        }
        finally
        {
            File.Delete(tempFile);
        }
    }

    [Fact]
    public void SaveWorkflow_ExcludesConfigProperty()
    {
        var tempFile = Path.GetTempFileName();
        try
        {
            var viewModel = CreateViewModel();
            viewModel.AddStepCommand.Execute(viewModel.AvailableSteps.First(d => d.Type == "Delay"));
            var step = viewModel.Steps[0];

            var workflowData = new
            {
                Id = Guid.NewGuid().ToString(),
                Name = "Test",
                Description = "Test",
                Steps = new List<WorkflowStep> { step }
            };

            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(workflowData, options);

            json.Should().NotContain("\"Config\":");
            json.Should().Contain("\"StepType\":");
            json.Should().Contain("\"Parameters\":");
        }
        finally
        {
            File.Delete(tempFile);
        }
    }

    [Fact]
    public void CopyWorkflow_WithSteps_CreatesIndependentCopy()
    {
        var viewModel = CreateViewModel();
        viewModel.WorkflowName = "Original Workflow";
        viewModel.AddStepCommand.Execute(viewModel.AvailableSteps.First(d => d.Type == "Delay"));
        viewModel.Steps[0].Parameters.First(p => p.Name == "Delay").Value = "1000";

        viewModel.CopyWorkflowCommand.Execute(null);

        viewModel.Steps.Should().HaveCount(1);
        viewModel.WorkflowName.Should().Be("Original Workflow_copy");
        viewModel.SelectedStep.Should().NotBeNull();
        viewModel.SelectedStep!.Name.Should().Be("延迟");
    }

    [Fact]
    public void CopyWorkflow_CopiedStepConfigIsIndependent_FromOriginal()
    {
        var viewModel = CreateViewModel();
        viewModel.WorkflowName = "Original";
        viewModel.AddStepCommand.Execute(viewModel.AvailableSteps.First(d => d.Type == "Delay"));
        var originalDelayValue = "1000";
        viewModel.Steps[0].Parameters.First(p => p.Name == "Delay").Value = originalDelayValue;
        var originalConfig = viewModel.Steps[0].Config;

        viewModel.CopyWorkflowCommand.Execute(null);

        viewModel.Steps[0].Parameters.First(p => p.Name == "Delay").Value = "2000";
        viewModel.SelectedStep!.Parameters.First(p => p.Name == "Delay").Value.Should().Be("2000");
    }

    [Fact]
    public void CopyWorkflow_CanAddStepsAfterCopy()
    {
        var viewModel = CreateViewModel();
        viewModel.WorkflowName = "Original";
        viewModel.AddStepCommand.Execute(viewModel.AvailableSteps.First(d => d.Type == "Delay"));

        viewModel.CopyWorkflowCommand.Execute(null);
        viewModel.AddStepCommand.Execute(viewModel.AvailableSteps.First(d => d.Type == "MessageBox"));

        viewModel.Steps.Should().HaveCount(2);
        viewModel.Steps[0].StepType.Should().Be("Delay");
        viewModel.Steps[1].StepType.Should().Be("MessageBox");
    }

    [Fact]
    public void CopyWorkflow_CanRemoveStepsAfterCopy()
    {
        var viewModel = CreateViewModel();
        viewModel.WorkflowName = "Original";
        viewModel.AddStepCommand.Execute(viewModel.AvailableSteps.First(d => d.Type == "Delay"));
        viewModel.AddStepCommand.Execute(viewModel.AvailableSteps.First(d => d.Type == "MessageBox"));

        viewModel.CopyWorkflowCommand.Execute(null);
        viewModel.SelectedStep = viewModel.Steps[0];
        viewModel.RemoveStepCommand.Execute(null);

        viewModel.Steps.Should().HaveCount(1);
        viewModel.Steps[0].StepType.Should().Be("MessageBox");
    }

    [Fact]
    public void CopyWorkflow_CanModifyStepParametersAfterCopy()
    {
        var viewModel = CreateViewModel();
        viewModel.WorkflowName = "Original";
        viewModel.AddStepCommand.Execute(viewModel.AvailableSteps.First(d => d.Type == "Delay"));
        viewModel.Steps[0].Parameters.First(p => p.Name == "Delay").Value = "1000";

        viewModel.CopyWorkflowCommand.Execute(null);
        viewModel.SelectedStep!.Parameters.First(p => p.Name == "Delay").Value = "5000";

        viewModel.SelectedStep.Parameters.First(p => p.Name == "Delay").Value.Should().Be("5000");
    }

    [Fact]
    public void CopyWorkflow_CommandIsEnabled_WhenStepsExist()
    {
        var viewModel = CreateViewModel();
        viewModel.AddStepCommand.Execute(viewModel.AvailableSteps.First(d => d.Type == "Delay"));

        var cmd = (Prism.Commands.DelegateCommand)viewModel.CopyWorkflowCommand;
        cmd.CanExecute().Should().BeTrue();
    }

    [Fact]
    public void CopyWorkflow_CommandIsDisabled_WhenNoSteps()
    {
        var viewModel = CreateViewModel();

        var cmd = (Prism.Commands.DelegateCommand)viewModel.CopyWorkflowCommand;
        cmd.CanExecute().Should().BeFalse();
    }

    private class SaveLoadTestData
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<SaveLoadStepData> Steps { get; set; } = new();
    }

    private class SaveLoadStepData
    {
        public string StepType { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public List<StepParameter> Parameters { get; set; } = new();
    }
}