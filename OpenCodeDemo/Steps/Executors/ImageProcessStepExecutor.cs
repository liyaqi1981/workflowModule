using OpenCodeDemo.Steps.Models;
using OpenCodeDemo.Services;

namespace OpenCodeDemo.Steps.Executors;

public class ImageProcessStepExecutor : IStepExecutor
{
    private readonly IServiceRegistry _registry;
    private readonly ILogService _log;

    public string StepType => "ImageProcess";

    public ImageProcessStepExecutor(IServiceRegistry registry, ILogService log)
    {
        _registry = registry;
        _log = log;
    }

    public async Task<bool> ExecuteAsync(WorkflowStep step, Action<string, StepLogLevel> progressCallback)
    {
        try
        {
            var config = step.Config as ImageProcessStepConfig;
            if (config == null)
            {
                progressCallback?.Invoke("[ImageProcess] Invalid config", StepLogLevel.ERROR);
                return false;
            }

            var algorithm = _registry.GetAlgorithmService(config.AlgorithmName);
            progressCallback?.Invoke($"[ImageProcess] Using algorithm: {algorithm.Name} ({algorithm.Description}), async={config.IsAsync}", StepLogLevel.INFO);

            ImageData? imageData = GetDataStepExecutor.LastImageData;
            if (imageData == null)
            {
                progressCallback?.Invoke("[ImageProcess] No image data available", StepLogLevel.ERROR);
                return false;
            }

            Dictionary<string, object> result;
            if (config.IsAsync)
            {
                result = await Task.Run(() => algorithm.Compute(imageData, config.ParamPath));
            }
            else
            {
                result = algorithm.Compute(imageData, config.ParamPath);
            }

            progressCallback?.Invoke($"[ImageProcess] Result: center=({result["centerX"]}, {result["centerY"]}), count={result["count"]}", StepLogLevel.INFO);
            return true;
        }
        catch (Exception ex)
        {
            progressCallback?.Invoke($"[ImageProcess] Error: {ex.Message}", StepLogLevel.ERROR);
            return false;
        }
    }
}