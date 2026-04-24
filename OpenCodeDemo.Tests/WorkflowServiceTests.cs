using FluentAssertions;
using OpenCodeDemo.Steps.Models;
using OpenCodeDemo.Services;

namespace OpenCodeDemo.Tests;

public class WorkflowServiceTests
{
    private WorkflowService CreateService()
    {
        var log = new LogService();
        var registry = new ServiceRegistry(log);
        ServiceLocator.Initialize(registry, log);
        return new WorkflowService();
    }

    [Fact]
    public void GetAvailableSteps_ReturnsEightStepTypes()
    {
        var service = CreateService();
        var steps = service.GetAvailableSteps();

        steps.Should().HaveCount(9);
        steps.Should().Contain(s => s.Type == "Delay");
        steps.Should().Contain(s => s.Type == "MessageBox");
        steps.Should().Contain(s => s.Type == "ReadFile");
        steps.Should().Contain(s => s.Type == "WriteFile");
        steps.Should().Contain(s => s.Type == "CvFindDots");
        steps.Should().Contain(s => s.Type == "PGSwitch");
        steps.Should().Contain(s => s.Type == "GetData");
        steps.Should().Contain(s => s.Type == "ImageProcess");
    }

    [Fact]
    public async Task ExecuteStepAsync_DelayStep_ReturnsTrue()
    {
        var service = CreateService();
        var step = new WorkflowStep
        {
            Name = "Test Delay",
            StepType = "Delay",
            Parameters = new List<StepParameter> { new StepParameter { Name = "Delay", Value = "100" } }
        };

        var logs = new List<string>();
        var result = await service.ExecuteStepAsync(step, (msg, level) => logs.Add(msg));

        result.Should().BeTrue();
        logs.Should().Contain(l => l.Contains("Starting delay"));
    }

    [Fact]
    public async Task ExecuteWorkflowAsync_MultipleSteps_ExecutesInOrder()
    {
        var service = CreateService();
        var steps = new List<WorkflowStep>
        {
            new WorkflowStep
            {
                Name = "Step 1",
                StepType = "Delay",
                Parameters = new List<StepParameter> { new StepParameter { Name = "Delay", Value = "50" } }
            },
            new WorkflowStep
            {
                Name = "Step 2",
                StepType = "Delay",
                Parameters = new List<StepParameter> { new StepParameter { Name = "Delay", Value = "50" } }
            }
        };

        var logs = new List<string>();
        var results = await service.ExecuteWorkflowAsync(steps, (msg, level) => logs.Add(msg));

        results.Should().HaveCount(2);
        results.Should().AllSatisfy(r => r.Should().BeTrue());
    }

    [Fact]
    public async Task ExecuteStepAsync_UnknownStepType_ReturnsFalse()
    {
        var service = CreateService();
        var step = new WorkflowStep { Name = "Unknown", StepType = "UnknownType" };

        var logs = new List<string>();
        var result = await service.ExecuteStepAsync(step, (msg, level) => logs.Add(msg));

        result.Should().BeFalse();
        logs.Should().Contain(l => l.Contains("Unknown step type"));
    }

    [Fact]
    public async Task ExecuteStepAsync_DelayStep_RespectsDuration()
    {
        var service = CreateService();
        var step = new WorkflowStep
        {
            Name = "Test Delay",
            StepType = "Delay",
            Parameters = new List<StepParameter> { new StepParameter { Name = "Delay", Value = "200" } }
        };

        var startTime = DateTime.Now;
        await service.ExecuteStepAsync(step, (msg, level) => { });
        var duration = DateTime.Now - startTime;

        duration.Should().BeGreaterThanOrEqualTo(TimeSpan.FromMilliseconds(200));
    }

    [Fact]
    public void GetAvailableSteps_ContainsCorrectParameterNames()
    {
        var service = CreateService();
        var steps = service.GetAvailableSteps();

        var delayStep = steps.First(s => s.Type == "Delay");
        delayStep.ParameterNames.Should().Contain("Delay");

        var messageBoxStep = steps.First(s => s.Type == "MessageBox");
        messageBoxStep.ParameterNames.Should().Contain("Message");

        var readFileStep = steps.First(s => s.Type == "ReadFile");
        readFileStep.ParameterNames.Should().Contain("FilePath");

        var writeFileStep = steps.First(s => s.Type == "WriteFile");
        writeFileStep.ParameterNames.Should().Contain("FilePath");
        writeFileStep.ParameterNames.Should().Contain("Content");

        var cvFindDotsStep = steps.First(s => s.Type == "CvFindDots");
        cvFindDotsStep.ParameterNames.Should().Contain("ImagePath");
        cvFindDotsStep.ParameterNames.Should().Contain("CfgJson");
        cvFindDotsStep.ParameterNames.Should().Contain("PositionPath");
    }
}