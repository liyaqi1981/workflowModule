namespace OpenCodeDemo.Services;

public class SimPGService : IPGService
{
    private readonly ILogService _log;

    public string Model { get; }

    public SimPGService(ILogService log, string model = "SimPG-V1")
    {
        _log = log;
        Model = model;
    }

    public Task PowerOnAsync()
    {
        _log.AppendLog($"[SimPG] PowerOn executed", StepLogLevel.INFO);
        return Task.CompletedTask;
    }

    public Task PowerOffAsync()
    {
        _log.AppendLog($"[SimPG] PowerOff executed", StepLogLevel.INFO);
        return Task.CompletedTask;
    }

    public Task CutTopImageAsync()
    {
        _log.AppendLog($"[SimPG] CutTopImage executed", StepLogLevel.INFO);
        return Task.CompletedTask;
    }

    public Task CutBottomImageAsync()
    {
        _log.AppendLog($"[SimPG] CutBottomImage executed", StepLogLevel.INFO);
        return Task.CompletedTask;
    }

    public Task CutImageByNameAsync(string imageName)
    {
        _log.AppendLog($"[SimPG] CutImageByName({imageName}) executed", StepLogLevel.INFO);
        return Task.CompletedTask;
    }
}