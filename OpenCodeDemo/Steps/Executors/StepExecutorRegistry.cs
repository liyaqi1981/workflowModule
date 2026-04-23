using System.Reflection;
using OpenCodeDemo.Steps.Models;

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

    public StepExecutorRegistry()
    {
        DiscoverExecutors();
    }

    private void DiscoverExecutors()
    {
        var executorType = typeof(IStepExecutor);
        var assembly = executorType.Assembly;

        foreach (var type in assembly.GetTypes())
        {
            if (type.IsClass && !type.IsAbstract && executorType.IsAssignableFrom(type))
            {
                var executor = (IStepExecutor)Activator.CreateInstance(type)!;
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
