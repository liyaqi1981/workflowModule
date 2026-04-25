using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace OpenCodeDemo.Steps.Models;

public enum StepStatus
{
    None,
    Running,
    Success,
    Error
}

public class WorkflowStep : INotifyPropertyChanged
{
    private string _id = Guid.NewGuid().ToString();
    private string _name = string.Empty;
    private string _description = string.Empty;
    private string _stepType = string.Empty;
    private List<StepParameter> _parameters = new();
    private StepConfigBase? _config;
    private int _stepIndex = -1;
    private StepStatus _status = StepStatus.None;
    private double _executionTimeMs = 0;

    [JsonIgnore]
    public string Id
    {
        get => _id;
        set { _id = value; OnPropertyChanged(); }
    }

    public string Name
    {
        get => _name;
        set { _name = value; OnPropertyChanged(); OnPropertyChanged(nameof(DisplayName)); }
    }

    [JsonIgnore]
    public string DisplayName => StepIndex >= 0 ? $"{StepIndex + 1}. {Name}" : Name;

    public string Description
    {
        get => _description;
        set { _description = value; OnPropertyChanged(); }
    }

    public string StepType
    {
        get => _stepType;
        set { _stepType = value; OnPropertyChanged(); }
    }

    public List<StepParameter> Parameters
    {
        get => _parameters;
        set { _parameters = value; OnPropertyChanged(); }
    }

    [JsonIgnore]
    public StepConfigBase? Config
    {
        get => _config;
        set { _config = value; OnPropertyChanged(); }
    }

    [JsonIgnore]
    public int StepIndex
    {
        get => _stepIndex;
        set { _stepIndex = value; OnPropertyChanged(); OnPropertyChanged(nameof(DisplayName)); }
    }

    [JsonIgnore]
    public StepStatus Status
    {
        get => _status;
        set { _status = value; OnPropertyChanged(); }
    }

    [JsonIgnore]
    public double ExecutionTimeMs
    {
        get => _executionTimeMs;
        set { _executionTimeMs = value; OnPropertyChanged(); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}