using System.Runtime.InteropServices;
using OpenCvSharp;

namespace OpenCodeDemo.Services;

public class SimCameraService : ICameraService
{
    private readonly ILogService _log;
    private readonly string _model;
    private int _exposureTime = 1000;

    public string Model => _model;

    public SimCameraService(ILogService log, string model = "SimCamera-V1")
    {
        _log = log;
        _model = model;
    }

    public Task<List<string>> GetCameraListAsync()
    {
        _log.Info($"[SimCamera:{_model}] GetCameraList -> ['SimCam0', 'SimCam1', 'SimCam2']");
        return Task.FromResult(new List<string> { "SimCam0", "SimCam1", "SimCam2" });
    }

    public Task<bool> OpenCameraAsync(string cameraId)
    {
        _log.Info($"[SimCamera:{_model}] OpenCamera({cameraId}) -> true");
        return Task.FromResult(true);
    }

    public Task<bool> CloseCameraAsync(string cameraId)
    {
        _log.Info($"[SimCamera:{_model}] CloseCamera({cameraId})");
        return Task.FromResult(true);
    }

    public Task<ImageData?> CaptureImageAsync(string cameraId, int exposureTime = 1000)
    {
        _log.Info($"[SimCamera:{_model}] CaptureImage(cameraId={cameraId}, exposure={exposureTime})");
        _exposureTime = exposureTime;

        try
        {
            int width = 5544;
            int height = 3684;
            int channels = 1;

            // Create synthetic grayscale image with gradient based on exposure
            var mat = new Mat(height, width, MatType.CV_8UC1);

            // Fill with data - simulate a gradient pattern
            var data = new byte[height * width];
            for (int i = 0; i < data.Length; i++)
            {
                int x = i % width;
                int y = i / width;
                data[i] = (byte)((((x / 100) + (y / 100) + exposureTime / 50) % 256));
            }
            Marshal.Copy(data, 0, mat.Data, data.Length);

            // Draw circular features using OpenCvSharp
            OpenCvSharp.Point center = new OpenCvSharp.Point(width / 2, height / 2);
            Cv2.Circle(mat, center, 100, new Scalar(200), 2);
            Cv2.Circle(mat, new OpenCvSharp.Point(width / 4, height / 4), 50, new Scalar(100), 2);
            Cv2.Circle(mat, new OpenCvSharp.Point(width * 3 / 4, height * 3 / 4), 50, new Scalar(150), 2);

            _log.Info($"[SimCamera:{_model}] Generated synthetic image {width}x{height}, type={mat.Type()}, channels={mat.Channels()}");
            return Task.FromResult<ImageData?>(ImageData.FromMat(mat));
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
        _exposureTime = exposureTime;
        return Task.CompletedTask;
    }
}