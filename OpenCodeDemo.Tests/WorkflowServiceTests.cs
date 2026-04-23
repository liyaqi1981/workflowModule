using FluentAssertions;
using OpenCodeDemo.Models;
using OpenCodeDemo.Services;

namespace OpenCodeDemo.Tests;

public class WorkflowServiceTests
{
    [Fact]
    public void GetAvailableSteps_ReturnsThreeStepTypes()
    {
        var service = new WorkflowService();
        var steps = service.GetAvailableSteps();

        steps.Should().HaveCount(3);
        steps.Should().Contain(s => s.Type == "Delay");
        steps.Should().Contain(s => s.Type == "MessageBox");
        steps.Should().Contain(s => s.Type == "FileOperation");
    }

    [Fact]
    public async Task ExecuteStepAsync_DelayStep_ReturnsTrue()
    {
        var service = new WorkflowService();
        var step = new WorkflowStep
        {
            Name = "Test Delay",
            StepType = "Delay",
            Parameters = new List<StepParameter> { new StepParameter { Name = "Duration (ms)", Value = "100" } }
        };

        var logs = new List<string>();
        var result = await service.ExecuteStepAsync(step, (msg, level) => logs.Add(msg));

        result.Should().BeTrue();
        logs.Should().Contain(l => l.Contains("Starting delay"));
    }

    [Fact]
    public async Task ExecuteWorkflowAsync_MultipleSteps_ExecutesInOrder()
    {
        var service = new WorkflowService();
        var steps = new List<WorkflowStep>
        {
            new WorkflowStep
            {
                Name = "Step 1",
                StepType = "Delay",
                Parameters = new List<StepParameter> { new StepParameter { Name = "Duration (ms)", Value = "50" } }
            },
            new WorkflowStep
            {
                Name = "Step 2",
                StepType = "Delay",
                Parameters = new List<StepParameter> { new StepParameter { Name = "Duration (ms)", Value = "50" } }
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
        var service = new WorkflowService();
        var step = new WorkflowStep { Name = "Unknown", StepType = "UnknownType" };

        var logs = new List<string>();
        var result = await service.ExecuteStepAsync(step, (msg, level) => logs.Add(msg));

        result.Should().BeFalse();
        logs.Should().Contain(l => l.Contains("Unknown step type"));
    }

    [Fact]
    public async Task ExecuteStepAsync_DelayStep_RespectsDuration()
    {
        var service = new WorkflowService();
        var step = new WorkflowStep
        {
            Name = "Test Delay",
            StepType = "Delay",
            Parameters = new List<StepParameter> { new StepParameter { Name = "Duration (ms)", Value = "200" } }
        };

        var startTime = DateTime.Now;
        await service.ExecuteStepAsync(step, (_, _) => { });
        var duration = DateTime.Now - startTime;

        duration.Should().BeGreaterThanOrEqualTo(TimeSpan.FromMilliseconds(200));
    }

    [Fact]
    public void GetAvailableSteps_ContainsCorrectParameterNames()
    {
        var service = new WorkflowService();
        var steps = service.GetAvailableSteps();

        var delayStep = steps.First(s => s.Type == "Delay");
        delayStep.ParameterNames.Should().Contain("Duration (ms)");

        var messageBoxStep = steps.First(s => s.Type == "MessageBox");
        messageBoxStep.ParameterNames.Should().Contain("Message");

        var fileOpStep = steps.First(s => s.Type == "FileOperation");
        fileOpStep.ParameterNames.Should().Contain("File Path");
        fileOpStep.ParameterNames.Should().Contain("Content");
        fileOpStep.ParameterNames.Should().Contain("Operation");
    }
}