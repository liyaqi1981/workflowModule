using System.ComponentModel;

namespace OpenCodeDemo.Steps.Models;

public class WorkflowSequenceStepConfig : StepConfigBase
{
    private string _pgModel = "SimPG-V1";
    private string _pgOperation = "CutImageByName";
    private string _imageName = string.Empty;
    private int _delayMs = 500;
    private string _dataSourceType = "CameraCapture";
    private string _cameraModel = "SimCamera-V1";
    private string _cameraId = "cam0";
    private int _exposureTime = 1000;
    private string _algorithmName = "BlobDetect";
    private string _sourceStepId = string.Empty;
    private bool _continueOnError = true;
    private bool _isAsync = false;

    public override string StepType => "WorkflowSequence";

    [DisplayName("PG型号")]
    [StepOptions("SimPG-V1", "SimPG-V2")]
    public string PGModel
    {
        get => _pgModel;
        set { if (_pgModel != value) { _pgModel = value; OnPropertyChanged(); } }
    }

    [DisplayName("PG操作")]
    [StepOptions("PowerOn", "PowerOff", "CutTopImage", "CutBottomImage", "CutImageByName", "Bypass")]
    public string PGOperation
    {
        get => _pgOperation;
        set { if (_pgOperation != value) { _pgOperation = value; OnPropertyChanged(); } }
    }

    [DisplayName("图片名称")]
    public string ImageName
    {
        get => _imageName;
        set { if (_imageName != value) { _imageName = value; OnPropertyChanged(); } }
    }

    [DisplayName("延时(ms)")]
    public int DelayMs
    {
        get => _delayMs;
        set { if (_delayMs != value) { _delayMs = value; OnPropertyChanged(); } }
    }

    [DisplayName("数据源类型")]
    [StepOptions("CameraCapture", "LoadImage", "PreviousStep")]
    public string DataSourceType
    {
        get => _dataSourceType;
        set { if (_dataSourceType != value) { _dataSourceType = value; OnPropertyChanged(); } }
    }

    [DisplayName("图像路径")]
    [BrowsePath(BrowsePathType.ImageFile)]
    public string ImagePath { get; set; } = string.Empty;

    [DisplayName("相机型号")]
    [StepOptions("SimCamera-V1", "SimCamera-V2")]
    public string CameraModel
    {
        get => _cameraModel;
        set { if (_cameraModel != value) { _cameraModel = value; OnPropertyChanged(); } }
    }

    [DisplayName("相机ID")]
    [StepOptions("cam0", "cam1")]
    public string CameraId
    {
        get => _cameraId;
        set { if (_cameraId != value) { _cameraId = value; OnPropertyChanged(); } }
    }

    [DisplayName("曝光时间")]
    public int ExposureTime
    {
        get => _exposureTime;
        set { if (_exposureTime != value) { _exposureTime = value; OnPropertyChanged(); } }
    }

    [DisplayName("算法名称")]
    [StepOptions("BlobDetect", "EdgeMatch", "TemplateMatch", "SaveImage")]
    public string AlgorithmName
    {
        get => _algorithmName;
        set { if (_algorithmName != value) { _algorithmName = value; OnPropertyChanged(); } }
    }

    [DisplayName("源步骤ID")]
    public string SourceStepId
    {
        get => _sourceStepId;
        set { if (_sourceStepId != value) { _sourceStepId = value; OnPropertyChanged(); } }
    }

    [DisplayName("出错后继续")]
    public bool ContinueOnError
    {
        get => _continueOnError;
        set { if (_continueOnError != value) { _continueOnError = value; OnPropertyChanged(); } }
    }

    [DisplayName("图像处理异步")]
    public bool IsAsync
    {
        get => _isAsync;
        set { if (_isAsync != value) { _isAsync = value; OnPropertyChanged(); } }
    }

    public bool IsCameraCapture() => DataSourceType == "CameraCapture";
    public bool IsLoadImage() => DataSourceType == "LoadImage";
    public bool IsPreviousStep() => DataSourceType == "PreviousStep";
}