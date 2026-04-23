using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace OpenCodeDemo.Steps.Models;

public class StepParameter : INotifyPropertyChanged
{
    private string _name = string.Empty;
    private string _value = string.Empty;
    private List<string>? _options;
    private bool _isFilePath;
    private bool _isFolderPath;

    public string Name
    {
        get => _name;
        set { _name = value; OnPropertyChanged(); }
    }

    public string Value
    {
        get => _value;
        set { _value = value; OnPropertyChanged(); }
    }

    public List<string>? Options
    {
        get => _options;
        set { _options = value; OnPropertyChanged(); }
    }

    public bool IsFilePath
    {
        get => _isFilePath;
        set { _isFilePath = value; OnPropertyChanged(); }
    }

    public bool IsFolderPath
    {
        get => _isFolderPath;
        set { _isFolderPath = value; OnPropertyChanged(); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
