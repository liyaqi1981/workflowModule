using OpenCodeDemo.Steps.Models;
using OpenCodeDemo.Services;

namespace OpenCodeDemo.Steps.Executors;

public class WriteFileStepExecutor : IStepExecutor
{
    public string StepType => "WriteFile";

    public Task<bool> ExecuteAsync(WorkflowStep step, Action<string, StepLogLevel> progressCallback)
    {
        return Task.Run(() =>
        {
            var pathParam = step.Parameters.FirstOrDefault(p => p.Name == "FilePath");
            var contentParam = step.Parameters.FirstOrDefault(p => p.Name == "Content");

            var path = pathParam?.Value ?? "";
            var content = contentParam?.Value ?? "";

            progressCallback?.Invoke($"[{step.Name}] Writing to file: {path}", StepLogLevel.INFO);

            try
            {
                System.IO.File.WriteAllText(path, content);
                progressCallback?.Invoke($"[{step.Name}] Written {content.Length} characters", StepLogLevel.INFO);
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
