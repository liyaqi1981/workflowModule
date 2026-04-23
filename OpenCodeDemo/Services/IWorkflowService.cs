using OpenCodeDemo.Models;

namespace OpenCodeDemo.Services;

public enum StepLogLevel { Debug, Info, Error }

public interface IWorkflowService
{
    IReadOnlyList<StepDefinition> GetAvailableSteps();
    Task<bool> ExecuteStepAsync(WorkflowStep step, Action<string, StepLogLevel> progressCallback);
    Task<List<bool>> ExecuteWorkflowAsync(IList<WorkflowStep> steps, Action<string, StepLogLevel> progressCallback);
}