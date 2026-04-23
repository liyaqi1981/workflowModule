using OpenCodeDemo.Models;

namespace OpenCodeDemo.Services;

public class DelayStepExecutor : IStepExecutor
{
    public string StepType => "Delay";

    public Task<bool> ExecuteAsync(WorkflowStep step, Action<string, StepLogLevel> progressCallback)
    {
        return Task.Run(async () =>
        {
            var delayParam = step.Parameters.FirstOrDefault(p => p.Name == "Duration (ms)");
            int duration = 1000;
            if (delayParam != null && int.TryParse(delayParam.Value, out int parsed))
            {
                duration = parsed;
            }

            progressCallback?.Invoke($"[{step.Name}] Starting delay of {duration}ms...", StepLogLevel.Debug);
            await Task.Delay(duration);
            progressCallback?.Invoke($"[{step.Name}] Delay completed.", StepLogLevel.Debug);
            return true;
        });
    }
}