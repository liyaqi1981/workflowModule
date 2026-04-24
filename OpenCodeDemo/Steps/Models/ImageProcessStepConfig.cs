using System.ComponentModel;

namespace OpenCodeDemo.Steps.Models;

public class ImageProcessStepConfig : StepConfigBase
{
    private string _algorithmName = "BlobDetect";
    private string _paramPath = string.Empty;
    private bool _isAsync = false;

    public override string StepType => "ImageProcess";

    [DisplayName("算法名称")]
    [StepOptions("BlobDetect", "EdgeMatch", "TemplateMatch", "SaveImage")]
    public string AlgorithmName
    {
        get => _algorithmName;
        set { if (_algorithmName != value) { _algorithmName = value; OnPropertyChanged(); } }
    }

    [DisplayName("参数路径")]
    [BrowsePath(BrowsePathType.OpenFile)]
    public string ParamPath
    {
        get => _paramPath;
        set { if (_paramPath != value) { _paramPath = value; OnPropertyChanged(); } }
    }

    [DisplayName("异步执行")]
    public bool IsAsync
    {
        get => _isAsync;
        set { if (_isAsync != value) { _isAsync = value; OnPropertyChanged(); } }
    }
}