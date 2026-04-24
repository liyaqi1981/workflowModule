using OpenCodeDemo.Steps.Models;
using OpenCodeDemo.Services;

namespace OpenCodeDemo.Steps.Executors;

public class PGSwitchStepExecutor : IStepExecutor
{
    private readonly IServiceRegistry _registry;
    private readonly ILogService _log;

    public string StepType => "PGSwitch";

    public PGSwitchStepExecutor(IServiceRegistry registry, ILogService log)
    {
        _registry = registry;
        _log = log;
    }

    public async Task<bool> ExecuteAsync(WorkflowStep step, Action<string, StepLogLevel> progressCallback)
    {
        try
        {
            var config = step.Config as PGSwitchStepConfig;
            if (config == null)
            {
                progressCallback?.Invoke("[PGSwitch] Invalid config", StepLogLevel.ERROR);
                return false;
            }

            var pg = _registry.GetPGService(config.PGModel);
            progressCallback?.Invoke($"[PGSwitch] Using PG model: {pg.Model}, operation: {config.Operation}", StepLogLevel.INFO);

            switch (config.Operation)
            {
                case "PowerOn":
                    await pg.PowerOnAsync();
                    progressCallback?.Invoke($"[PGSwitch] PowerOn completed", StepLogLevel.INFO);
                    break;
                case "PowerOff":
                    await pg.PowerOffAsync();
                    progressCallback?.Invoke($"[PGSwitch] PowerOff completed", StepLogLevel.INFO);
                    break;
                case "CutTopImage":
                    await pg.CutTopImageAsync();
                    progressCallback?.Invoke($"[PGSwitch] CutTopImage completed", StepLogLevel.INFO);
                    break;
                case "CutBottomImage":
                    await pg.CutBottomImageAsync();
                    progressCallback?.Invoke($"[PGSwitch] CutBottomImage completed", StepLogLevel.INFO);
                    break;
                case "CutImageByName":
                    await pg.CutImageByNameAsync(config.ImageName);
                    progressCallback?.Invoke($"[PGSwitch] CutImageByName: {config.ImageName}", StepLogLevel.INFO);
                    break;
                case "Bypass":
                    progressCallback?.Invoke($"[PGSwitch] Bypass - no operation performed", StepLogLevel.INFO);
                    break;
                default:
                    progressCallback?.Invoke($"[PGSwitch] Unknown operation: {config.Operation}", StepLogLevel.ERROR);
                    return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            progressCallback?.Invoke($"[PGSwitch] Error: {ex.Message}", StepLogLevel.ERROR);
            return false;
        }
    }
}