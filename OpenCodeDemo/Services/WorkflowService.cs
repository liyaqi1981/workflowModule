using System.Reflection;
using OpenCodeDemo.Steps.Executors;
using OpenCodeDemo.Steps.Models;

namespace OpenCodeDemo.Services;

public class WorkflowService : IWorkflowService
{
    private readonly IStepExecutorRegistry _registry;

    public WorkflowService()
    {
        _registry = new StepExecutorRegistry();
        RegisterBuiltInSteps();
    }

    private void RegisterBuiltInSteps()
    {
        var configTypes = Assembly.GetExecutingAssembly().GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.IsSubclassOf(typeof(StepConfigBase)));

        foreach (var configType in configTypes)
        {
            var stepType = configType.Name.Replace("StepConfig", "");
            var props = configType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.Name != "StepType");

            var stepDef = new StepDefinition
            {
                Type = stepType,
                Name = GetStepName(stepType),
                Description = GetStepDescription(stepType),
                ParameterNames = props.Select(p => p.Name).ToList()
            };

            if (_registry is StepExecutorRegistry r)
            {
                r.AddStepDefinition(stepDef);
            }
        }
    }

    private string GetStepName(string stepType)
    {
        return stepType switch
        {
            "Delay" => "延迟步骤",
            "MessageBox" => "消息框步骤",
            "ReadFile" => "读取文件步骤",
            "WriteFile" => "写入文件步骤",
            "CvFindDots" => "定位灯珠步骤",
            _ => stepType
        };
    }

    private string GetStepDescription(string stepType)
    {
        return stepType switch
        {
            "Delay" => "等待指定毫秒数",
            "MessageBox" => "显示一个消息框",
            "ReadFile" => "读取文件内容",
            "WriteFile" => "写入内容到文件",
            "CvFindDots" => "调用cvOled定位灯珠",
            _ => ""
        };
    }

    public IReadOnlyList<StepDefinition> GetAvailableSteps()
    {
        return _registry.GetAvailableSteps();
    }

    public async Task<bool> ExecuteStepAsync(WorkflowStep step, Action<string, StepLogLevel> progressCallback)
    {
        var executor = _registry.GetExecutor(step.StepType);
        if (executor != null)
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
