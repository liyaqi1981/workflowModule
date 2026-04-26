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
        _log.Info($"[SimPG] PowerOn executed");
        return Task.CompletedTask;
    }

    public Task PowerOffAsync()
    {
        _log.Info($"[SimPG] PowerOff executed");
        return Task.CompletedTask;
    }

    public Task CutTopImageAsync()
    {
        _log.Info($"[SimPG] CutTopImage executed");
        return Task.CompletedTask;
    }

    public Task CutBottomImageAsync()
    {
        _log.Info($"[SimPG] CutBottomImage executed");
        return Task.CompletedTask;
    }

    public Task CutImageByNameAsync(string imageName)
    {
        _log.Info($"[SimPG] CutImageByName({imageName}) executed");
        return Task.CompletedTask;
    }
}