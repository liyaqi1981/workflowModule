using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace OpenCodeDemo.Steps.Models;

public abstract class StepConfigBase : INotifyPropertyChanged
{
    private bool _continueOnError = true;

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public abstract string StepType { get; }

    [DisplayName("出错后继续")]
    public bool ContinueOnError
    {
        get => _continueOnError;
        set { if (_continueOnError != value) { _continueOnError = value; OnPropertyChanged(); } }
    }

    [JsonIgnore]
    public Func<string, List<string>>? GetStepOptionsCallback { get; set; }
}

public class DelayStepConfig : StepConfigBase
{
    private int _delay = 1000;

    public override string StepType => "Delay";

    [DisplayName("延迟时间 (ms)")]
    public int Delay
    {
        get => _delay;
        set { if (_delay != value) { _delay = value; OnPropertyChanged(); } }
    }
}

public class MessageBoxStepConfig : StepConfigBase
{
    private string _message = string.Empty;

    public override string StepType => "MessageBox";

    [DisplayName("消息内容")]
    public string Message
    {
        get => _message;
        set { if (_message != value) { _message = value; OnPropertyChanged(); } }
    }
}

public class ReadFileStepConfig : StepConfigBase
{
    private string _filePath = string.Empty;

    public override string StepType => "ReadFile";

    [DisplayName("文件路径")]
    [BrowsePath(BrowsePathType.OpenFile)]
    public string FilePath
    {
        get => _filePath;
        set { if (_filePath != value) { _filePath = value; OnPropertyChanged(); } }
    }
}

public class WriteFileStepConfig : StepConfigBase
{
    private string _filePath = string.Empty;
    private string _content = string.Empty;

    public override string StepType => "WriteFile";

    [DisplayName("文件路径")]
    [BrowsePath(BrowsePathType.SaveFile)]
    public string FilePath
    {
        get => _filePath;
        set { if (_filePath != value) { _filePath = value; OnPropertyChanged(); } }
    }

    [DisplayName("文件内容")]
    public string Content
    {
        get => _content;
        set { if (_content != value) { _content = value; OnPropertyChanged(); } }
    }
}

public class CvFindDotsStepConfig : StepConfigBase
{
    private string _imagePath = string.Empty;
    private string _cfgJson = string.Empty;
    private string _positionPath = string.Empty;

    public override string StepType => "CvFindDots";

    [DisplayName("图像路径")]
    [BrowsePath(BrowsePathType.ImageFile)]
    public string ImagePath
    {
        get => _imagePath;
        set { if (_imagePath != value) { _imagePath = value; OnPropertyChanged(); } }
    }

    [DisplayName("配置JSON")]
    public string CfgJson
    {
        get => _cfgJson;
        set { if (_cfgJson != value) { _cfgJson = value; OnPropertyChanged(); } }
    }

    [DisplayName("位置输出路径")]
    [BrowsePath(BrowsePathType.PositionFile)]
    public string PositionPath
    {
        get => _positionPath;
        set { if (_positionPath != value) { _positionPath = value; OnPropertyChanged(); } }
    }
}
