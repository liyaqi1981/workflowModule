using System.ComponentModel;

namespace OpenCodeDemo.Steps.Models;

public enum DataSourceType
{
    CameraCapture,
    LoadImage,
    PreviousStep
}

public class GetDataStepConfig : StepConfigBase
{
    private string _sourceType = "CameraCapture";
    private string _cameraModel = "SimCamera-V1";
    private string _cameraId = "cam0";
    private int _exposureTime = 1000;
    private string _imagePath = string.Empty;
    private string _sourceStepId = string.Empty;

    public override string StepType => "GetData";

    [DisplayName("数据源类型")]
    [StepOptions("CameraCapture", "LoadImage", "PreviousStep")]
    public string SourceType
    {
        get => _sourceType;
        set { if (_sourceType != value) { _sourceType = value; OnPropertyChanged(); } }
    }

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

    [DisplayName("图像路径")]
    [BrowsePath(BrowsePathType.ImageFile)]
    public string ImagePath
    {
        get => _imagePath;
        set { if (_imagePath != value) { _imagePath = value; OnPropertyChanged(); } }
    }

    [DisplayName("源步骤ID")]
    public string SourceStepId
    {
        get => _sourceStepId;
        set { if (_sourceStepId != value) { _sourceStepId = value; OnPropertyChanged(); } }
    }

    public DataSourceType GetSourceTypeEnum()
    {
        return SourceType switch
        {
            "LoadImage" => DataSourceType.LoadImage,
            "PreviousStep" => DataSourceType.PreviousStep,
            _ => DataSourceType.CameraCapture
        };
    }
}