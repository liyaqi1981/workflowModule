using OpenCodeDemo.Models;

namespace OpenCodeDemo.Services;

public interface IStepExecutor
{
    string StepType { get; }
    Task<bool> ExecuteAsync(WorkflowStep step, Action<string, StepLogLevel> progressCallback);
}