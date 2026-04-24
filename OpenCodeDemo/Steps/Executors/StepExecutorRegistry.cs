using System.Reflection;
using OpenCodeDemo.Steps.Models;
using OpenCodeDemo.Services;

namespace OpenCodeDemo.Steps.Executors;

public interface IStepExecutorRegistry
{
    void Register(IStepExecutor executor);
    IStepExecutor? GetExecutor(string stepType);
    IReadOnlyList<StepDefinition> GetAvailableSteps();
    Type? GetConfigType(string stepType);
}

public class StepExecutorRegistry : IStepExecutorRegistry
{
    private readonly Dictionary<string, IStepExecutor> _executors = new();
    private readonly Dictionary<string, Type> _configTypes = new();
    private readonly List<StepDefinition> _stepDefinitions = new();

    private readonly IServiceRegistry _registry;
    private readonly ILogService _log;

    public StepExecutorRegistry()
    {
        _registry = ServiceLocator.Registry;
        _log = ServiceLocator.Log;
        DiscoverExecutors();
    }

    private void DiscoverExecutors()
    {
        var executorType = typeof(IStepExecutor);

        var executorTypes = new[]
        {
            typeof(WorkflowSequenceStepExecutor),
            typeof(PGSwitchStepExecutor),
            typeof(GetDataStepExecutor),
            typeof(ImageProcessStepExecutor),
            typeof(DelayStepExecutor),
            typeof(MessageBoxStepExecutor),
            typeof(ReadFileStepExecutor),
            typeof(WriteFileStepExecutor),
            typeof(CvFindDotsStepExecutor)
        };

        foreach (var type in executorTypes)
        {
            if (type.IsClass && !type.IsAbstract && executorType.IsAssignableFrom(type))
            {
                IStepExecutor executor;
                var ctorWithServices = type.GetConstructor(new[] { typeof(IServiceRegistry), typeof(ILogService) });
                if (ctorWithServices != null)
                {
                    executor = (IStepExecutor)Activator.CreateInstance(type, _registry, _log)!;
                }
                else
                {
                    executor = (IStepExecutor)Activator.CreateInstance(type)!;
                }
                Register(executor);
            }
        }
    }

    public void Register(IStepExecutor executor)
    {
        _executors[executor.StepType] = executor;

        var configTypeName = $"{executor.GetType().Namespace}.{executor.StepType}StepConfig";
        var configType = executor.GetType().Assembly.GetType(configTypeName);
        if (configType != null)
        {
            _configTypes[executor.StepType] = configType;
        }
    }

    public IStepExecutor? GetExecutor(string stepType)
    {
        return _executors.TryGetValue(stepType, out var executor) ? executor : null;
    }

    public IReadOnlyList<StepDefinition> GetAvailableSteps()
    {
        return _stepDefinitions;
    }

    public Type? GetConfigType(string stepType)
    {
        return _configTypes.TryGetValue(stepType, out var type) ? type : null;
    }

    internal void AddStepDefinition(StepDefinition definition)
    {
        _stepDefinitions.Add(definition);
    }
}
