using OpenCodeDemo.Models;

namespace OpenCodeDemo.Services;

public class MessageBoxStepExecutor : IStepExecutor
{
    public string StepType => "MessageBox";

    public Task<bool> ExecuteAsync(WorkflowStep step, Action<string> progressCallback)
    {
        return Task.Run(() =>
        {
            var messageParam = step.Parameters.FirstOrDefault(p => p.Name == "Message");
            var message = messageParam?.Value ?? "No message provided";

            progressCallback?.Invoke($"[{step.Name}] Showing message: {message}");
            System.Windows.MessageBox.Show(message, step.Name);
            progressCallback?.Invoke($"[{step.Name}] Message box closed.");
            return true;
        });
    }
}