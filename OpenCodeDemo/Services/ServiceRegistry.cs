using cvColorVision;

namespace OpenCodeDemo.Services;

public interface IServiceRegistry
{
    IPGService GetPGService(string model);
    ICameraService GetCameraService(string model);
    IAlgorithmService GetAlgorithmService(string name);
    List<string> GetAvailablePGModels();
    List<string> GetAvailableCameraModels();
    List<string> GetAvailableAlgorithms();
}

public class ServiceRegistry : IServiceRegistry
{
    private readonly Dictionary<string, IPGService> _pgServices = new();
    private readonly Dictionary<string, ICameraService> _cameraServices = new();
    private readonly Dictionary<string, IAlgorithmService> _algorithmServices = new();
    private readonly ILogService _log;

    public ServiceRegistry(ILogService log)
    {
        _log = log;
        RegisterBuiltInServices();
    }

    private void RegisterBuiltInServices()
    {
        _pgServices["SimPG-V1"] = new SimPGService(_log, "SimPG-V1");
        _pgServices["SimPG-V2"] = new SimPGService(_log, "SimPG-V2");

        _cameraServices["SimCamera-V1"] = new SimCameraService(_log, "SimCamera-V1");
        _cameraServices["SimCamera-V2"] = new SimCameraService(_log, "SimCamera-V2");
        _cameraServices["Camera-CV_Q"] = new CameraService(_log, "Camera-CV_Q", CameraModel.QHY_USB, CameraMode.CV_MODE);
        _cameraServices["Camera-CV_BV"] = new CameraService(_log, "Camera-CV_BV", CameraModel.QHY_USB, CameraMode.BV_MODE);
        _cameraServices["Camera-CV_LV"] = new CameraService(_log, "Camera-CV_LV", CameraModel.QHY_USB, CameraMode.LV_MODE);

        _algorithmServices["BlobDetect"] = new SimAlgorithmService(_log, "BlobDetect", "Blob detection algorithm");
        _algorithmServices["EdgeMatch"] = new SimAlgorithmService(_log, "EdgeMatch", "Edge matching algorithm");
        _algorithmServices["TemplateMatch"] = new SimAlgorithmService(_log, "TemplateMatch", "Template matching algorithm");
        _algorithmServices["SaveImage"] = new SaveImageAlgorithmService(_log);
    }

    public IPGService GetPGService(string model) =>
        _pgServices.TryGetValue(model, out var s) ? s : _pgServices.Values.First();

    public ICameraService GetCameraService(string model) =>
        _cameraServices.TryGetValue(model, out var s) ? s : _cameraServices.Values.First();

    public IAlgorithmService GetAlgorithmService(string name) =>
        _algorithmServices.TryGetValue(name, out var s) ? s : _algorithmServices.Values.First();

    public List<string> GetAvailablePGModels() => _pgServices.Keys.ToList();
    public List<string> GetAvailableCameraModels() => _cameraServices.Keys.ToList();
    public List<string> GetAvailableAlgorithms() => _algorithmServices.Keys.ToList();
}