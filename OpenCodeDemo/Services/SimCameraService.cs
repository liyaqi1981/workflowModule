using System.IO;
using OpenCvSharp;
using OpenCodeDemo.Services;

namespace OpenCodeDemo.Services;

public class SimCameraService : ICameraService
{
    private readonly ILogService _log;
    private readonly string _model;
    private bool _isOpen;

    public string Model => _model;

    public SimCameraService(ILogService log, string model = "SimCamera-V1")
    {
        _log = log;
        _model = model;
        _isOpen = false;
    }

    public Task<List<string>> GetCameraListAsync()
    {
        _log.Info($"[SimCamera:{_model}] GetCameraList -> ['cam0', 'cam1']");
        return Task.FromResult(new List<string> { "cam0", "cam1" });
    }

    public Task<bool> OpenCameraAsync(string cameraId)
    {
        _log.Info($"[SimCamera:{_model}] OpenCamera({cameraId}) -> true");
        _isOpen = true;
        return Task.FromResult(true);
    }

    public Task<bool> CloseCameraAsync(string cameraId)
    {
        _log.Info($"[SimCamera:{_model}] CloseCamera({cameraId})");
        _isOpen = false;
        return Task.FromResult(true);
    }

    public Task<ImageData?> CaptureImageAsync(string cameraId, int exposureTime = 1000)
    {
        _log.Info($"[SimCamera:{_model}] CaptureImage(cameraId={cameraId}, exposure={exposureTime})");

        var imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "test.tif");
        if (!File.Exists(imagePath))
        {
            _log.Warn($"[SimCamera:{_model}] data/test.tif not found");
            return Task.FromResult<ImageData?>(null);
        }

        try
        {
            using var mat = Cv2.ImRead(imagePath, ImreadModes.Color);
            if (mat.Empty())
            {
                _log.Error($"[SimCamera:{_model}] Failed to read image");
                return Task.FromResult<ImageData?>(null);
            }

            _log.Info($"[SimCamera:{_model}] Captured image {mat.Width}x{mat.Height}, type={mat.Type()}, channels={mat.Channels()}");
            return Task.FromResult(ImageData.FromMat(mat));
        }
        catch (Exception ex)
        {
            _log.Error($"[SimCamera:{_model}] Error: {ex.Message}");
            return Task.FromResult<ImageData?>(null);
        }
    }

    public Task SetExposureTimeAsync(string cameraId, int exposureTime)
    {
        _log.Info($"[SimCamera:{_model}] SetExposureTime(cameraId={cameraId}, exposure={exposureTime})");
        return Task.CompletedTask;
    }
}