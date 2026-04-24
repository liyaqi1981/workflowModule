using System.Reflection;
using OpenCodeDemo.Steps.Executors;
using OpenCodeDemo.Steps.Factory;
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
                .Where(p => p.Name != "StepType" && p.Name != "GetStepOptionsCallback");

            var parameterOptions = new Dictionary<string, List<string>>();
            foreach (var prop in props)
            {
                var optionsAttr = prop.GetCustomAttribute<StepOptionsAttribute>();
                if (optionsAttr != null)
                {
                    parameterOptions[prop.Name] = optionsAttr.Options;
                }
            }

            var stepDef = new StepDefinition
            {
                Type = stepType,
                Name = GetStepName(stepType),
                Description = GetStepDescription(stepType),
                ParameterNames = props.Select(p => p.Name).ToList(),
                ParameterOptions = parameterOptions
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
            "Delay" => "延迟",
            "MessageBox" => "消息框",
            "ReadFile" => "读取文件",
            "WriteFile" => "写入文件",
            "CvFindDots" => "定位灯珠",
            "PGSwitch" => "PG操作",
            "GetData" => "获取数据",
            "ImageProcess" => "图像处理",
            "WorkflowSequence" => "复合流程",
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
            "PGSwitch" => "PG按名称切图",
            "GetData" => "获取图像数据(相机/文件/前一步)",
            "ImageProcess" => "使用算法进行计算",
            "WorkflowSequence" => "执行PG切图→延时→获取数据→图像处理",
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
            if (step.Config == null)
            {
                step.Config = StepConfigFactory.CreateConfig(step);
            }
            return await executor.ExecuteAsync(step, progressCallback);
        }

        progressCallback?.Invoke($"Unknown step type: {step.StepType}", StepLogLevel.ERROR);
        return false;
    }

    public async Task<List<bool>> ExecuteWorkflowAsync(IList<WorkflowStep> steps, Action<string, StepLogLevel> progressCallback)
    {
        var results = new List<bool>();

        try
        {
            for (int i = 0; i < steps.Count; i++)
            {
                progressCallback?.Invoke($"--- Step {i + 1}/{steps.Count}: {steps[i].Name} ---", StepLogLevel.INFO);
                var result = await ExecuteStepAsync(steps[i], progressCallback);
                results.Add(result);

                if (!result)
                {
                    var config = steps[i].Config;
                    var continueOnError = config?.ContinueOnError ?? true;
                    if (continueOnError)
                    {
                        progressCallback?.Invoke($"Step {i + 1} failed, continuing...", StepLogLevel.WARNING);
                    }
                    else
                    {
                        progressCallback?.Invoke($"Step {i + 1} failed, stopping workflow...", StepLogLevel.ERROR);
                        break;
                    }
                }
            }
        }
        finally
        {
            ImageDataStore.Instance.Clear();
        }

        return results;
    }
}
