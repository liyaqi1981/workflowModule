using System.IO;
using OpenCvSharp;
using OpenCodeDemo.Services;

namespace OpenCodeDemo.Services;

public class SimAlgorithmService : IAlgorithmService
{
    private readonly ILogService _log;

    public string Name { get; }
    public string Description { get; }

    public SimAlgorithmService(ILogService log, string name, string description)
    {
        _log = log;
        Name = name;
        Description = description;
    }

    public Task<Dictionary<string, object>> ComputeAsync(ImageData image, string paramPath)
    {
        _log.AppendLog($"[{Name}] Compute(image={image.Width}x{image.Height}, paramPath={paramPath})", StepLogLevel.INFO);
        return SimComputeAsync(paramPath);
    }

    public Task<Dictionary<string, object>> ComputeAsync(string imagePath, string paramPath)
    {
        _log.AppendLog($"[{Name}] Compute(imagePath={imagePath}, paramPath={paramPath})", StepLogLevel.INFO);
        if (File.Exists(imagePath))
        {
            using var mat = Cv2.ImRead(imagePath);
            _log.AppendLog($"[{Name}] Loaded image {mat.Width}x{mat.Height} from {Path.GetFileName(imagePath)}", StepLogLevel.INFO);
        }
        return SimComputeAsync(paramPath);
    }

    private Task<Dictionary<string, object>> SimComputeAsync(string paramPath)
    {
        return Task.FromResult(SimCompute(paramPath));
    }

    public Dictionary<string, object> Compute(ImageData image, string paramPath)
    {
        _log.AppendLog($"[{Name}] Compute(image={image.Width}x{image.Height}, paramPath={paramPath})", StepLogLevel.INFO);
        return SimCompute(paramPath);
    }

    private Dictionary<string, object> SimCompute(string paramPath)
    {
        var result = new Dictionary<string, object>
        {
            { "centerX", 100.5 },
            { "centerY", 200.5 },
            { "radius", 50.0 },
            { "count", 5 }
        };
        _log.AppendLog($"[{Name}] Computation complete: center=({result["centerX"]}, {result["centerY"]}), radius={result["radius"]}, count={result["count"]}", StepLogLevel.INFO);
        return result;
    }
}

public class SaveImageAlgorithmService : IAlgorithmService
{
    private readonly ILogService _log;

    public string Name => "SaveImage";
    public string Description => "Save image to file using OpenCV";

    public SaveImageAlgorithmService(ILogService log)
    {
        _log = log;
    }

    public Task<Dictionary<string, object>> ComputeAsync(ImageData image, string paramPath)
    {
        _log.AppendLog($"[SaveImage] Save image {image.Width}x{image.Height} to {paramPath}", StepLogLevel.INFO);
        return Task.Run(() =>
        {
            var result = new Dictionary<string, object>();
            try
            {
                using var mat = image.ToMat();
                var dir = Path.GetDirectoryName(paramPath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                Cv2.ImWrite(paramPath, mat);
                result["success"] = true;
                result["path"] = paramPath;
                _log.AppendLog($"[SaveImage] Image saved to {paramPath}", StepLogLevel.INFO);
            }
            catch (Exception ex)
            {
                result["success"] = false;
                result["error"] = ex.Message;
                _log.AppendLog($"[SaveImage] Error: {ex.Message}", StepLogLevel.ERROR);
            }
            return result;
        });
    }

    public Task<Dictionary<string, object>> ComputeAsync(string imagePath, string paramPath)
    {
        _log.AppendLog($"[SaveImage] Load and save image from {imagePath} to {paramPath}", StepLogLevel.INFO);
        return Task.Run(() =>
        {
            var result = new Dictionary<string, object>();
            try
            {
                using var mat = Cv2.ImRead(imagePath);
                if (mat.Empty())
                {
                    result["success"] = false;
                    result["error"] = "Failed to read image";
                    return result;
                }

                var dir = Path.GetDirectoryName(paramPath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                Cv2.ImWrite(paramPath, mat);
                result["success"] = true;
                result["path"] = paramPath;
                _log.AppendLog($"[SaveImage] Image saved to {paramPath}", StepLogLevel.INFO);
            }
            catch (Exception ex)
            {
                result["success"] = false;
                result["error"] = ex.Message;
                _log.AppendLog($"[SaveImage] Error: {ex.Message}", StepLogLevel.ERROR);
            }
            return result;
        });
    }

    public Dictionary<string, object> Compute(ImageData image, string paramPath)
    {
        _log.AppendLog($"[SaveImage] Save image {image.Width}x{image.Height} to {paramPath}", StepLogLevel.INFO);
        var result = new Dictionary<string, object>();
        try
        {
            using var mat = image.ToMat();
            var dir = Path.GetDirectoryName(paramPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            Cv2.ImWrite(paramPath, mat);
            result["success"] = true;
            result["path"] = paramPath;
            _log.AppendLog($"[SaveImage] Image saved to {paramPath}", StepLogLevel.INFO);
        }
        catch (Exception ex)
        {
            result["success"] = false;
            result["error"] = ex.Message;
            _log.AppendLog($"[SaveImage] Error: {ex.Message}", StepLogLevel.ERROR);
        }
        return result;
    }
}