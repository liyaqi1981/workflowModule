using OpenCodeDemo.Steps.Models;
using OpenCodeDemo.Services;

namespace OpenCodeDemo.Steps.Executors;

public class ReadFileStepExecutor : IStepExecutor
{
    public string StepType => "ReadFile";

    public Task<bool> ExecuteAsync(WorkflowStep step, Action<string, StepLogLevel> progressCallback)
    {
        return Task.Run(() =>
        {
            var pathParam = step.Parameters.FirstOrDefault(p => p.Name == "FilePath");
            var path = pathParam?.Value ?? "";

            progressCallback?.Invoke($"[{step.Name}] Reading file: {path}", StepLogLevel.INFO);

            try
            {
                if (System.IO.File.Exists(path))
                {
                    var content = System.IO.File.ReadAllText(path);
                    progressCallback?.Invoke($"[{step.Name}] Read content ({content.Length} chars): {content.Substring(0, Math.Min(100, content.Length))}...", StepLogLevel.INFO);
                }
                else
                {
                    progressCallback?.Invoke($"[{step.Name}] File not found: {path}", StepLogLevel.ERROR);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                progressCallback?.Invoke($"[{step.Name}] Error: {ex.Message}", StepLogLevel.ERROR);
                return false;
            }
        });
    }
}
