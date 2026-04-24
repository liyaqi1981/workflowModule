namespace OpenCodeDemo.Services;

public interface ICameraService
{
    string Model { get; }
    Task<List<string>> GetCameraListAsync();
    Task<bool> OpenCameraAsync(string cameraId);
    Task<bool> CloseCameraAsync(string cameraId);
    Task<ImageData?> CaptureImageAsync(string cameraId, int exposureTime = 1000);
    Task SetExposureTimeAsync(string cameraId, int exposureTime);
}