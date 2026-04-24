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
        _log.AppendLog($"[SimCamera:{_model}] GetCameraList -> ['cam0', 'cam1']", StepLogLevel.INFO);
        return Task.FromResult(new List<string> { "cam0", "cam1" });
    }

    public Task<bool> OpenCameraAsync(string cameraId)
    {
        _log.AppendLog($"[SimCamera:{_model}] OpenCamera({cameraId}) -> true", StepLogLevel.INFO);
        _isOpen = true;
        return Task.FromResult(true);
    }

    public Task<bool> CloseCameraAsync(string cameraId)
    {
        _log.AppendLog($"[SimCamera:{_model}] CloseCamera({cameraId})", StepLogLevel.INFO);
        _isOpen = false;
        return Task.FromResult(true);
    }

    public Task<ImageData?> CaptureImageAsync(string cameraId, int exposureTime = 1000)
    {
        _log.AppendLog($"[SimCamera:{_model}] CaptureImage(cameraId={cameraId}, exposure={exposureTime})", StepLogLevel.INFO);

        var imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "test.tif");
        if (!File.Exists(imagePath))
        {
            _log.AppendLog($"[SimCamera:{_model}] data/test.tif not found", StepLogLevel.WARNING);
            return Task.FromResult<ImageData?>(null);
        }

        try
        {
            using var mat = Cv2.ImRead(imagePath, ImreadModes.Color);
            if (mat.Empty())
            {
                _log.AppendLog($"[SimCamera:{_model}] Failed to read image", StepLogLevel.ERROR);
                return Task.FromResult<ImageData?>(null);
            }

            _log.AppendLog($"[SimCamera:{_model}] Captured image {mat.Width}x{mat.Height}, type={mat.Type()}, channels={mat.Channels()}", StepLogLevel.INFO);
            return Task.FromResult(ImageData.FromMat(mat));
        }
        catch (Exception ex)
        {
            _log.AppendLog($"[SimCamera:{_model}] Error: {ex.Message}", StepLogLevel.ERROR);
            return Task.FromResult<ImageData?>(null);
        }
    }

    public Task SetExposureTimeAsync(string cameraId, int exposureTime)
    {
        _log.AppendLog($"[SimCamera:{_model}] SetExposureTime(cameraId={cameraId}, exposure={exposureTime})", StepLogLevel.INFO);
        return Task.CompletedTask;
    }
}