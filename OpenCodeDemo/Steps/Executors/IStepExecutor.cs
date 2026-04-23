using OpenCodeDemo.Steps.Models;
using OpenCodeDemo.Services;

namespace OpenCodeDemo.Steps.Executors;

public interface IStepExecutor
{
    string StepType { get; }
    Task<bool> ExecuteAsync(WorkflowStep step, Action<string, StepLogLevel> progressCallback);
}
