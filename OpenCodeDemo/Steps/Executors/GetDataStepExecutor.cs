using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using OpenCodeDemo.Steps.Models;
using OpenCodeDemo.Services;

namespace OpenCodeDemo.Steps.Executors;

public class GetDataStepExecutor : IStepExecutor
{
    private readonly IServiceRegistry _registry;
    private readonly ILogService _log;

    public string StepType => "GetData";

    public static ImageData? LastImageData { get; internal set; }

    public GetDataStepExecutor(IServiceRegistry registry, ILogService log)
    {
        _registry = registry;
        _log = log;
    }

    public async Task<bool> ExecuteAsync(WorkflowStep step, Action<string, StepLogLevel> progressCallback)
    {
        try
        {
            var config = step.Config as GetDataStepConfig;
            if (config == null)
            {
                progressCallback?.Invoke("[GetData] Invalid config", StepLogLevel.ERROR);
                return false;
            }

            ImageData? imageData = null;

            switch (config.GetSourceTypeEnum())
            {
                case DataSourceType.CameraCapture:
                    imageData = await CaptureFromCameraAsync(config, progressCallback);
                    break;
                case DataSourceType.LoadImage:
                    imageData = await LoadImageAsync(config, progressCallback);
                    break;
                case DataSourceType.PreviousStep:
                    imageData = GetPreviousStepData(config, progressCallback);
                    break;
            }

            if (imageData != null)
            {
                var stepKey = $"{step.StepIndex + 1}. {step.Name}";
                ImageDataStore.Instance.Store(stepKey, step.StepType, imageData);
                progressCallback?.Invoke($"[GetData] Got image {imageData.Width}x{imageData.Height}, channels={imageData.Channels}, stored as: {stepKey}", StepLogLevel.INFO);
                return true;
            }

            progressCallback?.Invoke("[GetData] Failed to get image data", StepLogLevel.WARNING);
            return false;
        }
        catch (Exception ex)
        {
            progressCallback?.Invoke($"[GetData] Error: {ex.Message}", StepLogLevel.ERROR);
            return false;
        }
    }

    private async Task<ImageData?> CaptureFromCameraAsync(GetDataStepConfig config, Action<string, StepLogLevel> progressCallback)
    {
        var camera = _registry.GetCameraService(config.CameraModel);
        progressCallback?.Invoke($"[GetData] Using camera: {camera.Model}", StepLogLevel.INFO);
        return await camera.CaptureImageAsync(config.CameraId, config.ExposureTime);
    }

    private async Task<ImageData?> LoadImageAsync(GetDataStepConfig config, Action<string, StepLogLevel> progressCallback)
    {
        if (!File.Exists(config.ImagePath))
        {
            progressCallback?.Invoke($"[GetData] Image not found: {config.ImagePath}", StepLogLevel.ERROR);
            return null;
        }

        return await Task.Run(() =>
        {
            try
            {
                using var bmp = new Bitmap(config.ImagePath);
                var rect = new Rectangle(0, 0, bmp.Width, bmp.Height);
                var bmpData = bmp.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
                var data = new byte[bmpData.Stride * bmp.Height];
                Marshal.Copy(bmpData.Scan0, data, 0, data.Length);
                bmp.UnlockBits(bmpData);

                progressCallback?.Invoke($"[GetData] Loaded image {bmp.Width}x{bmp.Height} from {Path.GetFileName(config.ImagePath)}", StepLogLevel.INFO);

                return new ImageData
                {
                    Width = bmp.Width,
                    Height = bmp.Height,
                    Type = Path.GetExtension(config.ImagePath).TrimStart('.').ToUpper(),
                    Channels = 3,
                    Data = data
                };
            }
            catch (Exception ex)
            {
                progressCallback?.Invoke($"[GetData] Failed to load image: {ex.Message}", StepLogLevel.ERROR);
                return null;
            }
        });
    }

    private ImageData? GetPreviousStepData(GetDataStepConfig config, Action<string, StepLogLevel> progressCallback)
    {
        if (string.IsNullOrEmpty(config.SourceStepId))
        {
            progressCallback?.Invoke("[GetData] Source step ID is empty", StepLogLevel.ERROR);
            return null;
        }

        var imageData = ImageDataStore.Instance.Get(config.SourceStepId);
        if (imageData == null)
        {
            progressCallback?.Invoke($"[GetData] No image data found for step ID: {config.SourceStepId}", StepLogLevel.ERROR);
            return null;
        }

        progressCallback?.Invoke($"[GetData] Retrieved image data from step ID: {config.SourceStepId}", StepLogLevel.INFO);
        return imageData;
    }
}