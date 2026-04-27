using FluentAssertions;
using OpenCodeDemo.Steps.Models;

namespace OpenCodeDemo.Tests;

public class WorkflowStepTests
{
    [Fact]
    public void WorkflowStep_NewInstance_HasUniqueId()
    {
        var step1 = new WorkflowStep();
        var step2 = new WorkflowStep();

        step1.Id.Should().NotBe(step2.Id);
    }


    [Fact]
    public void WorkflowStep_Parameters_CanBeModified()
    {
        var step = new WorkflowStep
        {
            Name = "Test",
            StepType = "Test",
            Parameters = new List<StepParameter>
            {
                new StepParameter { Name = "Param1", Value = "Value1" }
            }
        };

        step.Parameters.Should().HaveCount(1);
        step.Parameters[0].Name.Should().Be("Param1");
        step.Parameters[0].Value.Should().Be("Value1");
    }

    [Fact]
    public void StepParameter_PropertyChanged_RaisesEvent()
    {
        var param = new StepParameter();
        var changed = false;

        param.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == "Value")
                changed = true;
        };

        param.Value = "new value";

        changed.Should().BeTrue();
    }

    [Fact]
    public void WorkflowStep_Name_PropertyChangeRaisesEvent()
    {
        var step = new WorkflowStep();
        var changed = false;
        step.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == "Name")
                changed = true;
        };

        step.Name = "New Name";

        changed.Should().BeTrue();
        step.Name.Should().Be("New Name");
    }

    [Fact]
    public void WorkflowStep_StepType_CanBeSet()
    {
        var step = new WorkflowStep { StepType = "Delay" };

        step.StepType.Should().Be("Delay");
    }

    [Fact]
    public void StepParameter_Value_CanBeUpdated()
    {
        var param = new StepParameter { Name = "Test", Value = "Initial" };

        param.Value = "Updated";

        param.Value.Should().Be("Updated");
    }
}