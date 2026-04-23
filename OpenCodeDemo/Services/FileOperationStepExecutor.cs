using OpenCodeDemo.Models;

namespace OpenCodeDemo.Services;

public class FileOperationStepExecutor : IStepExecutor
{
    public string StepType => "FileOperation";

    public Task<bool> ExecuteAsync(WorkflowStep step, Action<string, StepLogLevel> progressCallback)
    {
        return Task.Run(() =>
        {
            var pathParam = step.Parameters.FirstOrDefault(p => p.Name == "File Path");
            var contentParam = step.Parameters.FirstOrDefault(p => p.Name == "Content");
            var operationParam = step.Parameters.FirstOrDefault(p => p.Name == "Operation");

            var path = pathParam?.Value ?? "";
            var content = contentParam?.Value ?? "";
            var operation = operationParam?.Value ?? "Read";

            progressCallback?.Invoke($"[{step.Name}] Performing {operation} on {path}", StepLogLevel.Info);

            try
            {
                if (operation == "Write")
                {
                    System.IO.File.WriteAllText(path, content);
                    progressCallback?.Invoke($"[{step.Name}] Written content to {path}", StepLogLevel.Info);
                }
                else if (operation == "Read")
                {
                    if (System.IO.File.Exists(path))
                    {
                        var readContent = System.IO.File.ReadAllText(path);
                        progressCallback?.Invoke($"[{step.Name}] Read content: {readContent.Substring(0, Math.Min(100, readContent.Length))}...", StepLogLevel.Info);
                    }
                    else
                    {
                        progressCallback?.Invoke($"[{step.Name}] File not found: {path}", StepLogLevel.Error);
                        return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                progressCallback?.Invoke($"[{step.Name}] Error: {ex.Message}", StepLogLevel.Error);
                return false;
            }
        });
    }
}