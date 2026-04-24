using System.ComponentModel;

namespace OpenCodeDemo.Steps.Models;

public class PGSwitchStepConfig : StepConfigBase
{
    private string _pgModel = "SimPG-V1";
    private string _operation = "CutImageByName";
    private string _imageName = string.Empty;

    public override string StepType => "PGSwitch";

    [DisplayName("PG型号")]
    [StepOptions("SimPG-V1", "SimPG-V2")]
    public string PGModel
    {
        get => _pgModel;
        set { if (_pgModel != value) { _pgModel = value; OnPropertyChanged(); } }
    }

    [DisplayName("操作")]
    [StepOptions("PowerOn", "PowerOff", "CutTopImage", "CutBottomImage", "CutImageByName", "Bypass")]
    public string Operation
    {
        get => _operation;
        set { if (_operation != value) { _operation = value; OnPropertyChanged(); } }
    }

    [DisplayName("图片名称")]
    public string ImageName
    {
        get => _imageName;
        set { if (_imageName != value) { _imageName = value; OnPropertyChanged(); } }
    }
}