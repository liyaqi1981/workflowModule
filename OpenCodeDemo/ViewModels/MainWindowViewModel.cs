using System.Collections.ObjectModel;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows.Input;
using Microsoft.Win32;
using OpenCodeDemo.Models;
using OpenCodeDemo.Services;
using Prism.Commands;
using Prism.Mvvm;

namespace OpenCodeDemo.ViewModels;

public class MainWindowViewModel : BindableBase
{
    private readonly IWorkflowService _workflowService;
    private ObservableCollection<WorkflowStep> _steps = new();
    private WorkflowStep? _selectedStep;
    private string _logMessages = string.Empty;
    private bool _isExecuting;

    public MainWindowViewModel()
    {
        _workflowService = new WorkflowService();

        AddStepCommand = new DelegateCommand<StepDefinition>(AddStep);
        RemoveStepCommand = new DelegateCommand(RemoveStep, CanRemoveStep);
        ExecuteWorkflowCommand = new DelegateCommand(async () => await ExecuteWorkflowAsync(), () => !IsExecuting && Steps.Count > 0);
        BrowseFileCommand = new DelegateCommand<StepParameter>(BrowseFile);
        MoveUpCommand = new DelegateCommand(MoveUp, CanMoveUp);
        MoveDownCommand = new DelegateCommand(MoveDown, CanMoveDown);
        SaveWorkflowCommand = new DelegateCommand(SaveWorkflow, () => Steps.Count > 0);
        LoadWorkflowCommand = new DelegateCommand(LoadWorkflow);
        ClearLogCommand = new DelegateCommand(ClearLog);
        SaveLogCommand = new DelegateCommand(SaveLog, () => !string.IsNullOrEmpty(LogMessages));

        LoadAvailableSteps();
    }

    public ObservableCollection<WorkflowStep> Steps
    {
        get => _steps;
        set
        {
            if (SetProperty(ref _steps, value))
            {
                ((DelegateCommand)ExecuteWorkflowCommand).RaiseCanExecuteChanged();
            }
        }
    }

    public WorkflowStep? SelectedStep
    {
        get => _selectedStep;
        set
        {
            if (SetProperty(ref _selectedStep, value))
            {
                ((DelegateCommand)RemoveStepCommand).RaiseCanExecuteChanged();
                ((DelegateCommand)MoveUpCommand).RaiseCanExecuteChanged();
                ((DelegateCommand)MoveDownCommand).RaiseCanExecuteChanged();
            }
        }
    }

    public string LogMessages
    {
        get => _logMessages;
        set => SetProperty(ref _logMessages, value);
    }

    public bool IsExecuting
    {
        get => _isExecuting;
        set
        {
            if (SetProperty(ref _isExecuting, value))
            {
                ((DelegateCommand)ExecuteWorkflowCommand).RaiseCanExecuteChanged();
            }
        }
    }

    public ObservableCollection<StepDefinition> AvailableSteps { get; } = new();

    public ICommand AddStepCommand { get; }
    public ICommand RemoveStepCommand { get; }
    public ICommand ExecuteWorkflowCommand { get; }
    public ICommand BrowseFileCommand { get; }
    public ICommand MoveUpCommand { get; }
    public ICommand MoveDownCommand { get; }
    public ICommand SaveWorkflowCommand { get; }
    public ICommand LoadWorkflowCommand { get; }
    public ICommand ClearLogCommand { get; }
    public ICommand SaveLogCommand { get; }

    private void LoadAvailableSteps()
    {
        var definitions = _workflowService.GetAvailableSteps();
        foreach (var def in definitions)
        {
            AvailableSteps.Add(def);
        }
    }

    private void AddStep(StepDefinition? definition)
    {
        if (definition == null) return;

        var parameters = definition.ParameterNames.Select(paramName =>
        {
            var param = new StepParameter { Name = paramName };

            if (definition.ParameterOptions.TryGetValue(paramName, out var options))
            {
                param.Options = options;
                param.Value = options.First();
            }

            if (paramName == "File Path")
            {
                param.IsFolderPath = true;
            }

            return param;
        }).ToList();

        var step = new WorkflowStep
        {
            Name = definition.Name,
            StepType = definition.Type,
            Description = definition.Description,
            Parameters = parameters
        };

        Steps.Add(step);
        SelectedStep = step;
        ((DelegateCommand)ExecuteWorkflowCommand).RaiseCanExecuteChanged();
        ((DelegateCommand)SaveWorkflowCommand).RaiseCanExecuteChanged();
    }

    private void RemoveStep()
    {
        if (SelectedStep != null)
        {
            var stepToRemove = SelectedStep;
            Steps.Remove(stepToRemove);
            SelectedStep = Steps.LastOrDefault();
            ((DelegateCommand)RemoveStepCommand).RaiseCanExecuteChanged();
            ((DelegateCommand)ExecuteWorkflowCommand).RaiseCanExecuteChanged();
            ((DelegateCommand)SaveWorkflowCommand).RaiseCanExecuteChanged();
        }
    }

    private bool CanRemoveStep() => SelectedStep != null;

    private async Task ExecuteWorkflowAsync()
    {
        if (Steps.Count == 0) return;

        IsExecuting = true;
        LogMessages = string.Empty;

        try
        {
            AppendLog("=== Workflow Execution Started ===", LogLevel.Info);

            var results = await _workflowService.ExecuteWorkflowAsync(Steps.ToList(), (msg, level) =>
            {
                var vmLevel = level switch
                {
                    Services.StepLogLevel.Debug => LogLevel.Debug,
                    Services.StepLogLevel.Info => LogLevel.Info,
                    Services.StepLogLevel.Error => LogLevel.Error,
                    _ => LogLevel.Info
                };
                AppendLog(msg, vmLevel);
            });

            AppendLog("=== Workflow Execution Completed ===", LogLevel.Info);
            AppendLog($"Total Steps: {results.Count}, Success: {results.Count(r => r)}, Failed: {results.Count(r => !r)}", LogLevel.Info);
        }
        finally
        {
            IsExecuting = false;
        }
    }

    private enum LogLevel { Debug, Info, Error }

    private void AppendLog(string message, LogLevel level = LogLevel.Info)
    {
        string levelStr = level switch
        {
            LogLevel.Debug => "[DEBUG]",
            LogLevel.Info => "[INFO] ",
            LogLevel.Error => "[ERROR]",
            _ => "[INFO] "
        };
        LogMessages += $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {levelStr} {message}\n";
        ((DelegateCommand)SaveLogCommand).RaiseCanExecuteChanged();
    }

    private void BrowseFile(StepParameter? param)
    {
        if (param == null) return;

        if (param.IsFolderPath)
        {
            var dialog = new System.Windows.Forms.FolderBrowserDialog
            {
                Description = "选择文件夹",
                UseDescriptionForTitle = true
            };

            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                param.Value = dialog.SelectedPath;
            }
        }
        else
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Title = "选择文件",
                Filter = "所有文件 (*.*)|*.*"
            };

            if (dialog.ShowDialog() == true)
            {
                param.Value = dialog.FileName;
            }
        }
    }

    private void MoveUp()
    {
        if (SelectedStep == null) return;
        var index = Steps.IndexOf(SelectedStep);
        if (index > 0)
        {
            Steps.Move(index, index - 1);
            ((DelegateCommand)MoveUpCommand).RaiseCanExecuteChanged();
            ((DelegateCommand)MoveDownCommand).RaiseCanExecuteChanged();
        }
    }

    private bool CanMoveUp() => SelectedStep != null && Steps.IndexOf(SelectedStep) > 0;

    private void MoveDown()
    {
        if (SelectedStep == null) return;
        var index = Steps.IndexOf(SelectedStep);
        if (index < Steps.Count - 1)
        {
            Steps.Move(index, index + 1);
            ((DelegateCommand)MoveUpCommand).RaiseCanExecuteChanged();
            ((DelegateCommand)MoveDownCommand).RaiseCanExecuteChanged();
        }
    }

    private bool CanMoveDown() => SelectedStep != null && Steps.IndexOf(SelectedStep) < Steps.Count - 1;

    private void SaveWorkflow()
    {
        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            Title = "保存流程",
            Filter = "流程文件 (*.json)|*.json",
            DefaultExt = ".json"
        };

        if (dialog.ShowDialog() == true)
        {
            var workflowData = new WorkflowData
            {
                Steps = Steps.ToList()
            };

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };

            var json = JsonSerializer.Serialize(workflowData, options);
            System.IO.File.WriteAllText(dialog.FileName, json);
            AppendLog($"流程已保存到: {dialog.FileName}", LogLevel.Info);
        }
    }

    private void LoadWorkflow()
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Title = "加载流程",
            Filter = "流程文件 (*.json)|*.json"
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                var json = System.IO.File.ReadAllText(dialog.FileName);
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var workflowData = JsonSerializer.Deserialize<WorkflowData>(json, options);
                if (workflowData?.Steps != null)
                {
                    Steps.Clear();
                    foreach (var step in workflowData.Steps)
                    {
                        foreach (var param in step.Parameters)
                        {
                            var stepDef = AvailableSteps.FirstOrDefault(s => s.Type == step.StepType);
                            if (stepDef != null && stepDef.ParameterOptions.TryGetValue(param.Name, out var opts))
                            {
                                param.Options = opts;
                            }
                            if (param.Name == "File Path")
                            {
                                param.IsFolderPath = true;
                            }
                        }
                        Steps.Add(step);
                    }
                    SelectedStep = Steps.FirstOrDefault();
                    ((DelegateCommand)ExecuteWorkflowCommand).RaiseCanExecuteChanged();
                    ((DelegateCommand)SaveWorkflowCommand).RaiseCanExecuteChanged();
                    AppendLog($"流程已从: {dialog.FileName}", LogLevel.Info);
                }
            }
            catch (Exception ex)
            {
                AppendLog($"加载失败: {ex.Message}", LogLevel.Error);
            }
        }
    }

    private class WorkflowData
    {
        public List<WorkflowStep> Steps { get; set; } = new();
    }

    private void ClearLog()
    {
        LogMessages = string.Empty;
        ((DelegateCommand)SaveLogCommand).RaiseCanExecuteChanged();
    }

    private void SaveLog()
    {
        if (string.IsNullOrEmpty(LogMessages)) return;

        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            Title = "保存日志",
            Filter = "日志文件 (*.log)|*.log|文本文件 (*.txt)|*.txt",
            DefaultExt = ".log"
        };

        if (dialog.ShowDialog() == true)
        {
            System.IO.File.WriteAllText(dialog.FileName, LogMessages);
        }
    }
}