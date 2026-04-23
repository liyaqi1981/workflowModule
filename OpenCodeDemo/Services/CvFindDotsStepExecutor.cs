using OpenCodeDemo.Native;
using OpenCodeDemo.Models;

namespace OpenCodeDemo.Services;

public class CvFindDotsStepExecutor : IStepExecutor
{
    public string StepType => "CvFindDots";

    public Task<bool> ExecuteAsync(WorkflowStep step, Action<string, StepLogLevel> progressCallback)
    {
        return Task.Run(() =>
        {
            var imagePathParam = step.Parameters.FirstOrDefault(p => p.Name == "Image Path");
            var cfgJsonParam = step.Parameters.FirstOrDefault(p => p.Name == "Config JSON");
            var positionPathParam = step.Parameters.FirstOrDefault(p => p.Name == "Position Path");

            var imagePath = imagePathParam?.Value ?? "";
            var cfgJson = cfgJsonParam?.Value ?? "";
            var positionPath = positionPathParam?.Value ?? "";

            progressCallback?.Invoke($"[{step.Name}] Finding dots in image: {imagePath}", StepLogLevel.INFO);

            try
            {
                var error = CvOledWrapper.findDotsArrayImp(imagePath, cfgJson, positionPath);

                if (error == CvOledWrapper.CVOLED_ERROR.CVLED_SUCCESS)
                {
                    progressCallback?.Invoke($"[{step.Name}] Dots found successfully, position saved to: {positionPath}", StepLogLevel.INFO);
                    return true;
                }
                else
                {
                    progressCallback?.Invoke($"[{step.Name}] Failed with error code: {error}", StepLogLevel.ERROR);
                    return false;
                }
            }
            catch (Exception ex)
            {
                progressCallback?.Invoke($"[{step.Name}] Exception: {ex.Message}", StepLogLevel.ERROR);
                return false;
            }
        });
    }
}
