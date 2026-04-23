using System.ComponentModel;
using System.Reflection;
using OpenCodeDemo.Steps.Models;

namespace OpenCodeDemo.Steps.Factory;

public static class StepConfigFactory
{
    public static StepConfigBase CreateConfig(WorkflowStep step)
    {
        var configType = GetConfigType(step.StepType);
        if (configType == null)
            throw new NotSupportedException($"Step type {step.StepType} is not supported");

        var config = (StepConfigBase)Activator.CreateInstance(configType)!;
        UpdateConfigFromStep(config, step);
        return config;
    }

    public static void UpdateStep(StepConfigBase config, WorkflowStep step)
    {
        UpdateStepFromConfig(config, step);
    }

    private static Type? GetConfigType(string stepType)
    {
        var assembly = typeof(StepConfigBase).Assembly;
        var typeName = $"{typeof(StepConfigBase).Namespace}.{stepType}StepConfig";
        return assembly.GetType(typeName);
    }

    private static void UpdateConfigFromStep(StepConfigBase config, WorkflowStep step)
    {
        foreach (var param in step.Parameters)
        {
            var prop = config.GetType().GetProperty(param.Name);
            if (prop != null && prop.CanWrite)
            {
                var value = ConvertValue(param.Value, prop.PropertyType);
                prop.SetValue(config, value);
            }
        }
    }

    private static void UpdateStepFromConfig(StepConfigBase config, WorkflowStep step)
    {
        foreach (var param in step.Parameters)
        {
            var prop = config.GetType().GetProperty(param.Name);
            if (prop != null && prop.CanRead)
            {
                var value = prop.GetValue(config);
                param.Value = value?.ToString() ?? string.Empty;
            }
        }
    }

    private static object? ConvertValue(string? value, Type targetType)
    {
        if (string.IsNullOrEmpty(value))
            return targetType.IsValueType ? Activator.CreateInstance(targetType) : null;

        if (targetType == typeof(string))
            return value;

        var converter = TypeDescriptor.GetConverter(targetType);
        if (converter.CanConvertFrom(typeof(string)))
            return converter.ConvertFrom(value);

        return Convert.ChangeType(value, targetType);
    }
}
