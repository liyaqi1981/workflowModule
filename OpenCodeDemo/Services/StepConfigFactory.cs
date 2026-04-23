using OpenCodeDemo.Models;

namespace OpenCodeDemo.Services;

public static class StepConfigFactory
{
    public static StepConfigBase CreateConfig(WorkflowStep step)
    {
        return step.StepType switch
        {
            "Delay" => CreateDelayConfig(step),
            "MessageBox" => CreateMessageBoxConfig(step),
            "ReadFile" => CreateReadFileConfig(step),
            "WriteFile" => CreateWriteFileConfig(step),
            _ => throw new NotSupportedException($"Step type {step.StepType} is not supported")
        };
    }

    public static void UpdateStep(StepConfigBase config, WorkflowStep step)
    {
        switch (config)
        {
            case DelayStepConfig delayConfig:
                UpdateDelayStep(delayConfig, step);
                break;
            case MessageBoxStepConfig msgConfig:
                UpdateMessageBoxStep(msgConfig, step);
                break;
            case ReadFileStepConfig readConfig:
                UpdateReadFileStep(readConfig, step);
                break;
            case WriteFileStepConfig writeConfig:
                UpdateWriteFileStep(writeConfig, step);
                break;
        }
    }

    private static DelayStepConfig CreateDelayConfig(WorkflowStep step)
    {
        var config = new DelayStepConfig();
        var delayParam = step.Parameters.FirstOrDefault(p => p.Name == "Duration (ms)");
        if (delayParam != null && int.TryParse(delayParam.Value, out int delay))
        {
            config.Delay = delay;
        }
        return config;
    }

    private static void UpdateDelayStep(DelayStepConfig config, WorkflowStep step)
    {
        var delayParam = step.Parameters.FirstOrDefault(p => p.Name == "Duration (ms)");
        if (delayParam != null)
        {
            delayParam.Value = config.Delay.ToString();
        }
    }

    private static MessageBoxStepConfig CreateMessageBoxConfig(WorkflowStep step)
    {
        var config = new MessageBoxStepConfig();
        var msgParam = step.Parameters.FirstOrDefault(p => p.Name == "Message");
        if (msgParam != null)
        {
            config.Message = msgParam.Value ?? string.Empty;
        }
        return config;
    }

    private static void UpdateMessageBoxStep(MessageBoxStepConfig config, WorkflowStep step)
    {
        var msgParam = step.Parameters.FirstOrDefault(p => p.Name == "Message");
        if (msgParam != null)
        {
            msgParam.Value = config.Message;
        }
    }

    private static ReadFileStepConfig CreateReadFileConfig(WorkflowStep step)
    {
        var config = new ReadFileStepConfig();
        var pathParam = step.Parameters.FirstOrDefault(p => p.Name == "File Path");
        if (pathParam != null)
        {
            config.FilePath = pathParam.Value ?? string.Empty;
        }
        return config;
    }

    private static void UpdateReadFileStep(ReadFileStepConfig config, WorkflowStep step)
    {
        var pathParam = step.Parameters.FirstOrDefault(p => p.Name == "File Path");
        if (pathParam != null)
        {
            pathParam.Value = config.FilePath;
        }
    }

    private static WriteFileStepConfig CreateWriteFileConfig(WorkflowStep step)
    {
        var config = new WriteFileStepConfig();
        var pathParam = step.Parameters.FirstOrDefault(p => p.Name == "File Path");
        var contentParam = step.Parameters.FirstOrDefault(p => p.Name == "Content");
        if (pathParam != null)
        {
            config.FilePath = pathParam.Value ?? string.Empty;
        }
        if (contentParam != null)
        {
            config.Content = contentParam.Value ?? string.Empty;
        }
        return config;
    }

    private static void UpdateWriteFileStep(WriteFileStepConfig config, WorkflowStep step)
    {
        var pathParam = step.Parameters.FirstOrDefault(p => p.Name == "File Path");
        var contentParam = step.Parameters.FirstOrDefault(p => p.Name == "Content");
        if (pathParam != null)
        {
            pathParam.Value = config.FilePath;
        }
        if (contentParam != null)
        {
            contentParam.Value = config.Content;
        }
    }
}