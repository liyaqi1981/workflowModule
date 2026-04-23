using OpenCodeDemo.Models;

namespace OpenCodeDemo.Services;

public class WorkflowService : IWorkflowService
{
    private readonly Dictionary<string, IStepExecutor> _executors = new();

    public WorkflowService()
    {
        RegisterExecutor(new DelayStepExecutor());
        RegisterExecutor(new MessageBoxStepExecutor());
        RegisterExecutor(new ReadFileStepExecutor());
        RegisterExecutor(new WriteFileStepExecutor());
    }

    private void RegisterExecutor(IStepExecutor executor)
    {
        _executors[executor.StepType] = executor;
    }

    public IReadOnlyList<StepDefinition> GetAvailableSteps()
    {
        return new List<StepDefinition>
        {
            new StepDefinition
            {
                Type = "Delay",
                Name = "延迟步骤",
                Description = "等待指定毫秒数",
                ParameterNames = new List<string> { "Duration (ms)" }
            },
            new StepDefinition
            {
                Type = "MessageBox",
                Name = "消息框步骤",
                Description = "显示一个消息框",
                ParameterNames = new List<string> { "Message" }
            },
            new StepDefinition
            {
                Type = "ReadFile",
                Name = "读取文件步骤",
                Description = "读取文件内容",
                ParameterNames = new List<string> { "File Path" }
            },
            new StepDefinition
            {
                Type = "WriteFile",
                Name = "写入文件步骤",
                Description = "写入内容到文件",
                ParameterNames = new List<string> { "File Path", "Content" }
            }
        };
    }

    public async Task<bool> ExecuteStepAsync(WorkflowStep step, Action<string, StepLogLevel> progressCallback)
    {
        if (_executors.TryGetValue(step.StepType, out var executor))
        {
            return await executor.ExecuteAsync(step, progressCallback);
        }

        progressCallback?.Invoke($"Unknown step type: {step.StepType}", StepLogLevel.ERROR);
        return false;
    }

    public async Task<List<bool>> ExecuteWorkflowAsync(IList<WorkflowStep> steps, Action<string, StepLogLevel> progressCallback)
    {
        var results = new List<bool>();

        for (int i = 0; i < steps.Count; i++)
        {
            progressCallback?.Invoke($"--- Step {i + 1}/{steps.Count}: {steps[i].Name} ---", StepLogLevel.INFO);
            var result = await ExecuteStepAsync(steps[i], progressCallback);
            results.Add(result);

            if (!result)
            {
                progressCallback?.Invoke($"Step {i + 1} failed, continuing...", StepLogLevel.WARNING);
            }
        }

        return results;
    }
}