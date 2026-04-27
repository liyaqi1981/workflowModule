using System.Runtime.InteropServices;
using cvColorVision;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OpenCvSharp;

namespace OpenCodeDemo.Services;

public class CameraService : ICameraService
{
    private readonly ILogService _log;
    private readonly string _model;
    private bool _isOpen;
    private IntPtr _cameraHandle = IntPtr.Zero;
    private string _cameraId = "";
    private readonly CameraModel _cameraModel;
    private readonly CameraMode _cameraMode;
    private readonly string _configPath;

    public string Model => _model;

    public CameraService(ILogService log, string model, CameraModel cameraModel = CameraModel.QHY_USB, CameraMode cameraMode = CameraMode.CV_MODE)
    {
        _log = log;
        _model = model;
        _cameraModel = cameraModel;
        _cameraMode = cameraMode;
        _configPath = "cfg\\sys.cfg";
        _isOpen = false;
    }

    public Task<List<string>> GetCameraListAsync()
    {
        try
        {
            var handle = cvCameraCSLib.CM_CreatCameraManagerV1(_cameraModel, _cameraMode, _configPath);
            if (handle == IntPtr.Zero)
            {
                _log.Error($"[Camera:{_model}] Failed to create camera manager");
                return Task.FromResult(new List<string>());
            }

            string cameraIds = "";
            if (cvCameraCSLib.GetAllCameraIDV1(_cameraModel, ref cameraIds))
            {
                var ids = ParseCameraIds(cameraIds);
                _log.Info($"[Camera:{_model}] Found cameras: {string.Join(", ", ids)}");
                cvCameraCSLib.ReleaseCameraManager(handle);
                return Task.FromResult(ids);
            }

            cvCameraCSLib.ReleaseCameraManager(handle);
            _log.Warn($"[Camera:{_model}] No cameras found");
            return Task.FromResult(new List<string>());
        }
        catch (Exception ex)
        {
            _log.Error($"[Camera:{_model}] GetCameraList error: {ex.Message}");
            return Task.FromResult(new List<string>());
        }
    }

    private List<string> ParseCameraIds(string json)
    {
        var ids = new List<string>();
        try
        {
            var jObject = JObject.Parse(json);
            var idArray = jObject["ID"];
            if (idArray != null)
            {
                foreach (var item in idArray)
                {
                    ids.Add(item.ToString().Trim());
                }
            }
        }
        catch (Exception ex)
        {
            _log.Warn($"[Camera:{_model}] Parse camera IDs error: {ex.Message}");
        }
        return ids;
    }

    public Task<bool> OpenCameraAsync(string cameraId)
    {
        try
        {
            if (_isOpen && _cameraId == cameraId)
            {
                _log.Info($"[Camera:{_model}] Camera {cameraId} already open");
                return Task.FromResult(true);
            }

            if (_cameraHandle != IntPtr.Zero)
            {
                cvCameraCSLib.CM_Close(_cameraHandle);
                cvCameraCSLib.ReleaseCameraManager(_cameraHandle);
                _cameraHandle = IntPtr.Zero;
            }

            _cameraHandle = cvCameraCSLib.CM_CreatCameraManagerV1(_cameraModel, _cameraMode, _configPath);
            if (_cameraHandle == IntPtr.Zero)
            {
                _log.Error($"[Camera:{_model}] Failed to create camera manager");
                return Task.FromResult(false);
            }

            cvCameraCSLib.CM_InitXYZ(_cameraHandle);
            cvCameraCSLib.CM_SetCameraID(_cameraHandle, cameraId);
            cvCameraCSLib.CM_SetTakeImageMode(_cameraHandle, TakeImageMode.Measure_Normal);
            cvCameraCSLib.CM_SetImageBpp(_cameraHandle, 8);

            var result = cvCameraCSLib.CM_Open(_cameraHandle);
            if (result != cvErrorDefine.CV_ERR_SUCCESS)
            {
                string errorMsg = "";
                cvCameraCSLib.CM_GetErrorMessage(result, ref errorMsg);
                _log.Error($"[Camera:{_model}] Failed to open camera {cameraId}: {errorMsg}");
                cvCameraCSLib.ReleaseCameraManager(_cameraHandle);
                _cameraHandle = IntPtr.Zero;
                return Task.FromResult(false);
            }

            _cameraId = cameraId;
            _isOpen = true;
            _log.Info($"[Camera:{_model}] Opened camera {cameraId}");
            return Task.FromResult(true);
        }
        catch (Exception ex)
        {
            _log.Error($"[Camera:{_model}] OpenCamera error: {ex.Message}");
            return Task.FromResult(false);
        }
    }

    public Task<bool> CloseCameraAsync(string cameraId)
    {
        try
        {
            if (_cameraHandle != IntPtr.Zero)
            {
                cvCameraCSLib.CM_Close(_cameraHandle);
                cvCameraCSLib.ReleaseCameraManager(_cameraHandle);
                _cameraHandle = IntPtr.Zero;
            }

            _isOpen = false;
            _cameraId = "";
            _log.Info($"[Camera:{_model}] Closed camera");
            return Task.FromResult(true);
        }
        catch (Exception ex)
        {
            _log.Error($"[Camera:{_model}] CloseCamera error: {ex.Message}");
            return Task.FromResult(false);
        }
    }

    public Task<ImageData?> CaptureImageAsync(string cameraId, int exposureTime = 1000)
    {
        try
        {
            if (!_isOpen || _cameraHandle == IntPtr.Zero)
            {
                _log.Error($"[Camera:{_model}] Camera not open");
                return Task.FromResult<ImageData?>(null);
            }

            if (exposureTime > 0)
            {
                cvCameraCSLib.CM_SetExpTime(_cameraHandle, exposureTime);
            }

            uint w = 0, h = 0;
            uint srcBpp = 0, dstBpp = 0, channels = 0;

            cvCameraCSLib.CM_GetSrcFrameInfo(_cameraHandle, ref w, ref h, ref srcBpp, ref channels);
            uint nLen = (srcBpp / 8) * w * h * channels;

            if (nLen == 0)
            {
                nLen = cvCameraCSLib.CM_GetFrameMemLength(_cameraHandle);
                if (nLen == 0)
                {
                    nLen = 5544 * 3684 * 1 * 2; // fallback
                }
            }

            var srcRawArray = new byte[nLen];
            var rawArray = new byte[nLen];

            var param = new GetFrameParam
            {
                channelCount = (int)channels,
                measureCount = 1,
                startBurst = 1,
                endBurst = 3,
                ob = 4,
                channels = new List<ChannelParam>()
            };

            string jsonParam = JsonConvert.SerializeObject(param);

            var result = cvCameraCSLib.CM_GetFrame(_cameraHandle, jsonParam, ref w, ref h, ref srcBpp, ref dstBpp, ref channels, srcRawArray, rawArray);

            if (result != cvErrorDefine.CV_ERR_SUCCESS)
            {
                string errorMsg = "";
                cvCameraCSLib.CM_GetErrorMessage(result, ref errorMsg);
                _log.Error($"[Camera:{_model}] Capture failed: {errorMsg}");
                return Task.FromResult<ImageData?>(null);
            }

            _log.Info($"[Camera:{_model}] Captured image {w}x{h}, bpp={srcBpp}, channels={channels}");

            var mat = new Mat((int)h, (int)w, GetMatType((int)channels, (int)srcBpp));
            if (srcRawArray.Length > 0)
            {
                Marshal.Copy(srcRawArray, 0, mat.Data, Math.Min(srcRawArray.Length, (int)(mat.Total() * mat.ElemSize())));
            }

            return Task.FromResult<ImageData?>(ImageData.FromMat(mat));
        }
        catch (Exception ex)
        {
            _log.Error($"[Camera:{_model}] CaptureImage error: {ex.Message}");
            return Task.FromResult<ImageData?>(null);
        }
    }

    private static MatType GetMatType(int channels, int bpp)
    {
        if (channels == 1)
        {
            return bpp == 16 ? MatType.CV_16UC1 : MatType.CV_8UC1;
        }
        else if (channels == 3)
        {
            return bpp == 16 ? MatType.CV_16UC3 : MatType.CV_8UC3;
        }
        return MatType.CV_8UC3;
    }

    public Task SetExposureTimeAsync(string cameraId, int exposureTime)
    {
        try
        {
            if (_cameraHandle != IntPtr.Zero && _isOpen)
            {
                cvCameraCSLib.CM_SetExpTime(_cameraHandle, exposureTime);
                _log.Info($"[Camera:{_model}] Set exposure time to {exposureTime}");
            }
        }
        catch (Exception ex)
        {
            _log.Error($"[Camera:{_model}] SetExposureTime error: {ex.Message}");
        }
        return Task.CompletedTask;
    }
}
