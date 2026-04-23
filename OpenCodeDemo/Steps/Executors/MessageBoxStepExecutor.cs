using OpenCodeDemo.Steps.Models;
using OpenCodeDemo.Services;

namespace OpenCodeDemo.Steps.Executors;

public class MessageBoxStepExecutor : IStepExecutor
{
    public string StepType => "MessageBox";

    public Task<bool> ExecuteAsync(WorkflowStep step, Action<string, StepLogLevel> progressCallback)
    {
        return Task.Run(() =>
        {
            var messageParam = step.Parameters.FirstOrDefault(p => p.Name == "Message");
            var message = messageParam?.Value ?? "No message provided";

            progressCallback?.Invoke($"[{step.Name}] Showing message: {message}", StepLogLevel.INFO);
            System.Windows.MessageBox.Show(message, step.Name);
            progressCallback?.Invoke($"[{step.Name}] Message box closed.", StepLogLevel.INFO);
            return true;
        });
    }
}
