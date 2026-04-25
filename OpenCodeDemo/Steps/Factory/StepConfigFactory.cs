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

        if (step.Config != null)
        {
            CopyProperties(step.Config, config);
        }
        else
        {
            UpdateConfigFromStep(config, step);
        }

        return config;
    }

    public static StepConfigBase CreateDefaultConfig(string stepType)
    {
        var configType = GetConfigType(stepType);
        if (configType == null)
            throw new NotSupportedException($"Step type {stepType} is not supported");

        return (StepConfigBase)Activator.CreateInstance(configType)!;
    }

    public static void UpdateStep(StepConfigBase config, WorkflowStep step)
    {
        UpdateStepFromConfig(config, step);
    }

    public static void UpdateStepFromConfig(StepConfigBase config, WorkflowStep step)
    {
        var configProps = config.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance).ToList();
        var existingParams = step.Parameters.ToDictionary(p => p.Name, p => p);

        foreach (var prop in configProps)
        {
            if (prop.Name == "StepType" || prop.Name == "GetStepOptionsCallback" || !prop.CanRead) continue;

            var value = prop.GetValue(config);
            if (existingParams.TryGetValue(prop.Name, out var param))
            {
                param.Value = value?.ToString() ?? string.Empty;
            }
            else
            {
                step.Parameters.Add(new StepParameter
                {
                    Name = prop.Name,
                    Value = value?.ToString() ?? string.Empty,
                    Options = GetStepOptions(prop)
                });
            }
        }
    }

    private static Type? GetConfigType(string stepType)
    {
        var assembly = typeof(StepConfigBase).Assembly;
        var typeName = $"{typeof(StepConfigBase).Namespace}.{stepType}StepConfig";
        return assembly.GetType(typeName);
    }

    private static void CopyProperties(object source, object target)
    {
        foreach (var prop in source.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (prop.CanRead)
            {
                var value = prop.GetValue(source);
                var targetProp = target.GetType().GetProperty(prop.Name);
                if (targetProp != null && targetProp.CanWrite)
                {
                    targetProp.SetValue(target, value);
                }
            }
        }
    }

    private static void UpdateConfigFromStep(StepConfigBase config, WorkflowStep step)
    {
        foreach (var param in step.Parameters)
        {
            var prop = config.GetType().GetProperty(param.Name);
            if (prop != null && prop.CanWrite && prop.Name != "GetStepOptionsCallback")
            {
                var value = ConvertValue(param.Value, prop.PropertyType);
                prop.SetValue(config, value);
            }
        }
    }

    private static List<string>? GetStepOptions(PropertyInfo prop)
    {
        var attr = prop.GetCustomAttribute<StepOptionsAttribute>();
        return attr?.Options;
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