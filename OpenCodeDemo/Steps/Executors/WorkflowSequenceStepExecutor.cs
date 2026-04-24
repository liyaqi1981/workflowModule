using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using OpenCodeDemo.Steps.Models;
using OpenCodeDemo.Services;

namespace OpenCodeDemo.Steps.Executors;

public class WorkflowSequenceStepExecutor : IStepExecutor
{
    private readonly IServiceRegistry _registry;
    private readonly ILogService _log;

    public string StepType => "WorkflowSequence";

    public WorkflowSequenceStepExecutor(IServiceRegistry registry, ILogService log)
    {
        _registry = registry;
        _log = log;
    }

    public async Task<bool> ExecuteAsync(WorkflowStep step, Action<string, StepLogLevel> progressCallback)
    {
        try
        {
            var config = step.Config as WorkflowSequenceStepConfig;
            if (config == null)
            {
                progressCallback?.Invoke("[WorkflowSequence] Invalid config", StepLogLevel.ERROR);
                return false;
            }

            progressCallback?.Invoke("[WorkflowSequence] === Starting sequence ===", StepLogLevel.INFO);

            var pg = _registry.GetPGService(config.PGModel);
            await ExecutePGOperationAsync(pg, config.PGOperation, config.ImageName, progressCallback);
            progressCallback?.Invoke($"[WorkflowSequence] 1. PG操作完成: {config.PGOperation}", StepLogLevel.INFO);

            await Task.Delay(config.DelayMs);
            progressCallback?.Invoke($"[WorkflowSequence] 2. 延时完成: {config.DelayMs}ms", StepLogLevel.INFO);

            ImageData? imageData = null;
            if (config.IsCameraCapture())
            {
                var camera = _registry.GetCameraService(config.CameraModel);
                imageData = await camera.CaptureImageAsync(config.CameraId, config.ExposureTime);
                progressCallback?.Invoke($"[WorkflowSequence] 3. 相机获取数据完成: {imageData?.Width}x{imageData?.Height}", StepLogLevel.INFO);
            }
            else if (config.IsLoadImage())
            {
                imageData = await LoadImageFromFileAsync(config.ImagePath, progressCallback);
                progressCallback?.Invoke($"[WorkflowSequence] 3. 文件加载数据完成: {imageData?.Width}x{imageData?.Height}", StepLogLevel.INFO);
            }
            else if (config.IsPreviousStep())
            {
                imageData = GetDataStepExecutor.LastImageData;
                progressCallback?.Invoke($"[WorkflowSequence] 3. 使用前一步数据: {imageData?.Width}x{imageData?.Height}", StepLogLevel.INFO);
            }

            if (imageData == null)
            {
                progressCallback?.Invoke("[WorkflowSequence] 获取数据失败", StepLogLevel.ERROR);
                return false;
            }
            GetDataStepExecutor.LastImageData = imageData;
            var stepKey = $"{step.StepIndex + 1}. {step.Name}";
            ImageDataStore.Instance.Store(stepKey, step.StepType, imageData);

            var algorithm = _registry.GetAlgorithmService(config.AlgorithmName);
            Dictionary<string, object> result;
            if (config.IsAsync)
            {
                result = await Task.Run(() => algorithm.Compute(imageData, ""));
            }
            else
            {
                result = algorithm.Compute(imageData, "");
            }
            progressCallback?.Invoke($"[WorkflowSequence] 4. 图像处理完成: {algorithm.Name}, count={result["count"]}", StepLogLevel.INFO);

            progressCallback?.Invoke("[WorkflowSequence] === Sequence completed ===", StepLogLevel.INFO);
            return true;
        }
        catch (Exception ex)
        {
            progressCallback?.Invoke($"[WorkflowSequence] Error: {ex.Message}", StepLogLevel.ERROR);
            return false;
        }
    }

    private async Task ExecutePGOperationAsync(IPGService pg, string operation, string imageName, Action<string, StepLogLevel> progressCallback)
    {
        switch (operation)
        {
            case "PowerOn":
                await pg.PowerOnAsync();
                break;
            case "PowerOff":
                await pg.PowerOffAsync();
                break;
            case "CutTopImage":
                await pg.CutTopImageAsync();
                break;
            case "CutBottomImage":
                await pg.CutBottomImageAsync();
                break;
            case "CutImageByName":
                await pg.CutImageByNameAsync(imageName);
                break;
            case "Bypass":
                progressCallback?.Invoke("[WorkflowSequence] PG Bypass - no operation", StepLogLevel.INFO);
                break;
            default:
                progressCallback?.Invoke($"[WorkflowSequence] Unknown PG operation: {operation}", StepLogLevel.WARNING);
                break;
        }
    }

    private Task<ImageData?> LoadImageFromFileAsync(string imagePath, Action<string, StepLogLevel> progressCallback)
    {
        return Task.Run(() =>
        {
            if (!File.Exists(imagePath))
            {
                progressCallback?.Invoke($"[WorkflowSequence] Image file not found: {imagePath}", StepLogLevel.ERROR);
                return null;
            }

            try
            {
                using var bmp = new Bitmap(imagePath);
                var rect = new Rectangle(0, 0, bmp.Width, bmp.Height);
                var bmpData = bmp.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
                var data = new byte[bmpData.Stride * bmp.Height];
                Marshal.Copy(bmpData.Scan0, data, 0, data.Length);
                bmp.UnlockBits(bmpData);

                return new ImageData
                {
                    Width = bmp.Width,
                    Height = bmp.Height,
                    Type = Path.GetExtension(imagePath).TrimStart('.').ToUpper(),
                    Channels = 3,
                    Data = data
                };
            }
            catch (Exception ex)
            {
                progressCallback?.Invoke($"[WorkflowSequence] Failed to load image: {ex.Message}", StepLogLevel.ERROR);
                return null;
            }
        });
    }
}