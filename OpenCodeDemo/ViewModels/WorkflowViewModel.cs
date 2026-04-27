using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using OpenCodeDemo.Services;
using OpenCodeDemo.Steps.Factory;
using OpenCodeDemo.Steps.Models;
using OpenCodeDemo.Views;
using Prism.Commands;
using Prism.Mvvm;

namespace OpenCodeDemo.ViewModels;

public class WorkflowViewModel : BindableBase
{
    private readonly IWorkflowService _workflowService;
    private readonly ILogService _logService;
    private readonly IWorkflowRepository _workflowRepository;
    private readonly IWorkflowDialogService _dialogService;
    private readonly ILogAppender _logAppender;
    private ObservableCollection<WorkflowStep> _steps = new();
    private WorkflowStep? _selectedStep;
    private StepConfigBase? _selectedConfig;
    private bool _isExecuting;
    private string _workflowName = string.Empty;
    private string _workflowDescription = string.Empty;
    private List<string> _sourceStepOptions = new();
    private ObservableCollection<string> _savedWorkflowNames = new();
    private string _selectedSavedWorkflowName = string.Empty;
    private StepStatus _workflowResult = StepStatus.None;
    private double _totalExecutionTimeMs;
    private bool _hasUnsavedChanges;

    public WorkflowViewModel() : this(
        new WorkflowService(),
        new LogService(),
        new WorkflowRepository(),
        new WorkflowDialogService(),
        new MemoryAppender())
    {
    }

    public WorkflowViewModel(
        IWorkflowService workflowService,
        ILogService logService,
        IWorkflowRepository workflowRepository,
        IWorkflowDialogService dialogService,
        ILogAppender logAppender)
    {
        _workflowService = workflowService;
        _logService = logService;
        _workflowRepository = workflowRepository;
        _dialogService = dialogService;
        _logAppender = logAppender;
        _logService.PropertyChanged += OnLogServicePropertyChanged;

        AddStepCommand = new DelegateCommand<StepDefinition>(AddStep);
        RemoveStepCommand = new DelegateCommand(RemoveStep, CanRemoveStep);
        ExecuteWorkflowCommand = new DelegateCommand(async () => await ExecuteWorkflowAsync(), () => !IsExecuting && Steps.Count > 0);
        MoveUpCommand = new DelegateCommand(MoveUp, CanMoveUp);
        MoveDownCommand = new DelegateCommand(MoveDown, CanMoveDown);
        SaveWorkflowCommand = new DelegateCommand(SaveWorkflow, () => Steps.Count > 0 && _hasUnsavedChanges);
        DeleteWorkflowCommand = new DelegateCommand(DeleteWorkflow, () => !string.IsNullOrWhiteSpace(SelectedSavedWorkflowName));
        ExportWorkflowCommand = new DelegateCommand(ExportWorkflow, () => !string.IsNullOrWhiteSpace(SelectedSavedWorkflowName));
        ImportWorkflowCommand = new DelegateCommand(ImportWorkflow);
        NewWorkflowCommand = new DelegateCommand(NewWorkflow);
        CopyWorkflowCommand = new DelegateCommand(CopyWorkflow, () => Steps.Count > 0);
        ClearLogCommand = new DelegateCommand(ClearLog);
        SaveLogCommand = new DelegateCommand(SaveLog);

        LoadAvailableSteps();
        RefreshSavedWorkflowNames();
    }

    public string SelectedSavedWorkflowName
    {
        get => _selectedSavedWorkflowName;
        set
        {
            if (SetProperty(ref _selectedSavedWorkflowName, value))
            {
                ((DelegateCommand)DeleteWorkflowCommand).RaiseCanExecuteChanged();
                ((DelegateCommand)ExportWorkflowCommand).RaiseCanExecuteChanged();
                if (!string.IsNullOrWhiteSpace(value))
                {
                    LoadWorkflowFromDb();
                }
            }
        }
    }

    private void RefreshSavedWorkflowNames()
    {
        SavedWorkflowNames.Clear();
        var names = _workflowRepository.GetAllWorkflowNames();
        foreach (var name in names)
        {
            SavedWorkflowNames.Add(name);
        }
    }

    public ObservableCollection<WorkflowStep> Steps
    {
        get => _steps;
        set
        {
            if (SetProperty(ref _steps, value))
            {
                ((DelegateCommand)ExecuteWorkflowCommand).RaiseCanExecuteChanged();
                ((DelegateCommand)CopyWorkflowCommand).RaiseCanExecuteChanged();
            }
        }
    }

    public List<string> SourceStepOptions
    {
        get => _sourceStepOptions;
        private set => SetProperty(ref _sourceStepOptions, value);
    }

    public ObservableCollection<string> SavedWorkflowNames
    {
        get => _savedWorkflowNames;
        private set => SetProperty(ref _savedWorkflowNames, value);
    }

    public WorkflowStep? SelectedStep
    {
        get => _selectedStep;
        set
        {
            if (SetProperty(ref _selectedStep, value))
            {
                UpdateSelectedConfig();
                UpdateSourceStepOptions();
                ((DelegateCommand)RemoveStepCommand).RaiseCanExecuteChanged();
                ((DelegateCommand)MoveUpCommand).RaiseCanExecuteChanged();
                ((DelegateCommand)MoveDownCommand).RaiseCanExecuteChanged();
            }
        }
    }

    public StepConfigBase? SelectedConfig
    {
        get => _selectedConfig;
        private set => SetProperty(ref _selectedConfig, value);
    }

    public string LogMessages => _logService.LogMessages;
    public ObservableCollection<LogEntry> LogEntries => _logAppender.Entries;
    public ILogService LogService => _logService;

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

    public string WorkflowName
    {
        get => _workflowName;
        set => SetProperty(ref _workflowName, value);
    }

    public string WorkflowDescription
    {
        get => _workflowDescription;
        set => SetProperty(ref _workflowDescription, value);
    }

    public StepStatus WorkflowResult
    {
        get => _workflowResult;
        set { SetProperty(ref _workflowResult, value); }
    }

    public double TotalExecutionTimeMs
    {
        get => _totalExecutionTimeMs;
        set => SetProperty(ref _totalExecutionTimeMs, value);
    }

    public ObservableCollection<StepDefinition> AvailableSteps { get; } = new();

    public ICommand AddStepCommand { get; }
    public ICommand RemoveStepCommand { get; }
    public ICommand ExecuteWorkflowCommand { get; }
    public ICommand MoveUpCommand { get; }
    public ICommand MoveDownCommand { get; }
    public ICommand SaveWorkflowCommand { get; }
    public ICommand DeleteWorkflowCommand { get; }
    public ICommand ExportWorkflowCommand { get; }
    public ICommand ImportWorkflowCommand { get; }
    public ICommand NewWorkflowCommand { get; }
    public ICommand CopyWorkflowCommand { get; }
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

    private void OnLogServicePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ILogService.LogMessages))
        {
            RaisePropertyChanged(nameof(LogMessages));
        }
    }

    private void UpdateSelectedConfig()
    {
        if (_selectedConfig != null)
        {
            _selectedConfig.PropertyChanged -= OnConfigPropertyChanged;
        }

        if (_selectedStep == null)
        {
            SelectedConfig = null;
            return;
        }

        try
        {
            var config = StepConfigFactory.CreateConfig(_selectedStep);
            config.GetStepOptionsCallback = propertyName =>
            {
                if (propertyName == "SourceStepId")
                {
                    var previousGetDataSteps = new List<string>();
                    if (_selectedStep != null)
                    {
                        var currentIndex = Steps.IndexOf(_selectedStep);
                        for (int i = 0; i < currentIndex; i++)
                        {
                            var step = Steps[i];
                            if (step.StepType == "GetData" || step.StepType == "WorkflowSequence")
                            {
                                previousGetDataSteps.Add(step.DisplayName);
                            }
                        }
                    }
                    return previousGetDataSteps;
                }
                return new List<string>();
            };
            config.PropertyChanged += OnConfigPropertyChanged;
            SelectedConfig = config;
        }
        catch
        {
            SelectedConfig = null;
        }
    }

    private void UpdateSourceStepOptions()
    {
        var stepsWithImageData = new List<string>();
        for (int i = 0; i < Steps.Count; i++)
        {
            var step = Steps[i];
            if (step == SelectedStep) continue;
            var stepType = step.StepType;
            if (stepType == "GetData" || stepType == "ImageProcess" || stepType == "WorkflowSequence" || stepType == "CvFindDots")
            {
                stepsWithImageData.Add($"{step.StepIndex + 1}. {step.Name}");
            }
        }
        SourceStepOptions = stepsWithImageData;
        RaisePropertyChanged(nameof(SourceStepOptions));
    }

    private void OnConfigPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (_selectedStep == null || _selectedConfig == null) return;
        StepConfigFactory.UpdateStep(_selectedConfig, _selectedStep);
        _selectedStep.Config = _selectedConfig;
        _hasUnsavedChanges = true;
        ((DelegateCommand)SaveWorkflowCommand).RaiseCanExecuteChanged();
    }

    private void AddStep(StepDefinition? definition)
    {
        if (definition == null) return;

        var parameters = definition.ParameterNames.Select(paramName =>
        {
            var param = new StepParameter { Name = paramName };

            if (paramName == "FilePath")
            {
                param.IsFilePath = true;
            }

            if (definition.ParameterOptions.TryGetValue(paramName, out var options))
            {
                param.Options = options;
                param.Value = options.First();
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

        try
        {
            var config = StepConfigFactory.CreateDefaultConfig(definition.Type);
            step.Config = config;
            StepConfigFactory.UpdateStepFromConfig(config, step);
        }
        catch
        {
        }

        Steps.Add(step);
        UpdateStepIndices();
        SelectedStep = step;
        _hasUnsavedChanges = true;
        ((DelegateCommand)ExecuteWorkflowCommand).RaiseCanExecuteChanged();
        ((DelegateCommand)CopyWorkflowCommand).RaiseCanExecuteChanged();
        ((DelegateCommand)SaveWorkflowCommand).RaiseCanExecuteChanged();
        _logService.Info($"添加步骤: {definition.Name}");
    }

    private void RemoveStep()
    {
        if (SelectedStep != null)
        {
            var stepName = SelectedStep.Name;
            Steps.Remove(SelectedStep);
            UpdateStepIndices();
            SelectedStep = Steps.LastOrDefault();
            _hasUnsavedChanges = true;
            ((DelegateCommand)RemoveStepCommand).RaiseCanExecuteChanged();
            ((DelegateCommand)ExecuteWorkflowCommand).RaiseCanExecuteChanged();
            ((DelegateCommand)CopyWorkflowCommand).RaiseCanExecuteChanged();
            ((DelegateCommand)SaveWorkflowCommand).RaiseCanExecuteChanged();
            _logService.Info($"删除步骤: {stepName}");
        }
    }

    private bool CanRemoveStep() => SelectedStep != null;

    private async Task ExecuteWorkflowAsync()
    {
        if (Steps.Count == 0) return;

        IsExecuting = true;

        foreach (var step in Steps)
        {
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                step.Status = StepStatus.None;
                step.ExecutionTimeMs = 0;
            });
        }

        try
        {
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
                _logService.Info("=== Workflow Execution Started ==="));
            var totalStartTime = DateTime.Now;

            for (int i = 0; i < Steps.Count; i++)
            {
                var step = Steps[i];
                System.Windows.Application.Current.Dispatcher.Invoke(() =>
                {
                    step.Status = StepStatus.Running;
                });

                var stepStartTime = DateTime.Now;
                var result = await _workflowService.ExecuteWorkflowAsync(new List<WorkflowStep> { step }, (msg, level) =>
                {
                    System.Windows.Application.Current.Dispatcher.Invoke(() =>
                        _logService.AppendLog(msg, level));
                });
                var stepElapsed = (DateTime.Now - stepStartTime).TotalMilliseconds;

                System.Windows.Application.Current.Dispatcher.Invoke(() =>
                {
                    step.ExecutionTimeMs = stepElapsed;

                    if (result.Count > 0 && result[0])
                    {
                        step.Status = StepStatus.Success;
                        _logService.Info($"[OK] Step {i + 1}: {step.Name} ({stepElapsed:F0}ms)");
                    }
                    else
                    {
                        step.Status = StepStatus.Error;
                        _logService.Error($"[NG] Step {i + 1}: {step.Name} ({stepElapsed:F0}ms)");
                        var config = step.Config;
                        var continueOnError = config?.ContinueOnError ?? true;
                        if (!continueOnError)
                        {
                            _logService.Warn("流程停止执行（出错后继续=False）");
                        }
                    }
                });

                var config2 = step.Config;
                var continueOnError2 = config2?.ContinueOnError ?? true;
                if (!continueOnError2 && step.Status == StepStatus.Error)
                {
                    break;
                }
            }

            var totalElapsed = (DateTime.Now - totalStartTime).TotalMilliseconds;
            var successCount = Steps.Count(s => s.Status == StepStatus.Success);
            var errorCount = Steps.Count(s => s.Status == StepStatus.Error);
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                _logService.Info($"\n=== Workflow Execution Completed ===");
                _logService.Info($"Total: {Steps.Count}, OK: {successCount}, NG: {errorCount}, Time: {totalElapsed:F0}ms");
                TotalExecutionTimeMs = totalElapsed;
                WorkflowResult = errorCount > 0 ? StepStatus.Error : StepStatus.Success;
            });
        }
        finally
        {
            IsExecuting = false;
        }
    }

    private void MoveUp()
    {
        if (SelectedStep == null) return;
        var index = Steps.IndexOf(SelectedStep);
        if (index > 0)
        {
            Steps.Move(index, index - 1);
            UpdateStepIndices();
            SelectedStep = Steps[index - 1];
            _hasUnsavedChanges = true;
            ((DelegateCommand)MoveUpCommand).RaiseCanExecuteChanged();
            ((DelegateCommand)MoveDownCommand).RaiseCanExecuteChanged();
            _logService.Info($"步骤向上移动: {SelectedStep.Name}");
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
            UpdateStepIndices();
            SelectedStep = Steps[index + 1];
            _hasUnsavedChanges = true;
            ((DelegateCommand)MoveUpCommand).RaiseCanExecuteChanged();
            ((DelegateCommand)MoveDownCommand).RaiseCanExecuteChanged();
            _logService.Info($"步骤向下移动: {SelectedStep.Name}");
        }
    }

    private bool CanMoveDown() => SelectedStep != null && Steps.IndexOf(SelectedStep) < Steps.Count - 1;

    internal void UpdateStepIndices()
    {
        for (int i = 0; i < Steps.Count; i++)
        {
            Steps[i].StepIndex = i;
        }
    }

    private void SaveWorkflow()
    {
        if (string.IsNullOrWhiteSpace(WorkflowName))
        {
            _logService.Warn("请先输入流程名称");
            return;
        }

        var existingWorkflow = _workflowRepository.GetAllWorkflowNames().Contains(WorkflowName);
        var isOverwritingExisting = existingWorkflow && (WorkflowName != SelectedSavedWorkflowName || _hasUnsavedChanges);

        if (isOverwritingExisting)
        {
            var result = System.Windows.MessageBox.Show(
                $"流程 \"{WorkflowName}\" 已存在，是否覆盖？",
                "确认覆盖",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Question);

            if (result != System.Windows.MessageBoxResult.Yes)
            {
                _logService.Info("保存已取消");
                return;
            }
        }

        var workflow = new Workflow
        {
            Id = Guid.NewGuid().ToString(),
            Name = WorkflowName,
            Description = WorkflowDescription,
            Steps = Steps.ToList()
        };

        try
        {
            _workflowRepository.SaveWorkflow(workflow);
            RefreshSavedWorkflowNames();
            SelectedSavedWorkflowName = WorkflowName;
            _hasUnsavedChanges = false;
            ((DelegateCommand)SaveWorkflowCommand).RaiseCanExecuteChanged();
            _logService.Info($"流程已保存到数据库: {WorkflowName}");
        }
        catch (Exception ex)
        {
            _logService.Error($"保存失败: {ex.Message}");
        }
    }

    private void LoadWorkflowFromDb()
    {
        if (string.IsNullOrWhiteSpace(SelectedSavedWorkflowName))
        {
            return;
        }

        try
        {
            var workflow = _workflowRepository.LoadWorkflow(SelectedSavedWorkflowName);
            if (workflow != null)
            {
                WorkflowName = workflow.Name;
                WorkflowDescription = workflow.Description;
                Steps.Clear();
                foreach (var step in workflow.Steps)
                {
                    Steps.Add(step);
                }
                UpdateStepIndices();
                SelectedStep = Steps.FirstOrDefault();
                SelectedSavedWorkflowName = WorkflowName;
                _hasUnsavedChanges = false;
                ((DelegateCommand)ExecuteWorkflowCommand).RaiseCanExecuteChanged();
                ((DelegateCommand)CopyWorkflowCommand).RaiseCanExecuteChanged();
                ((DelegateCommand)SaveWorkflowCommand).RaiseCanExecuteChanged();
                _logService.Info($"已从数据库加载流程: {workflow.Name}");
            }
        }
        catch (Exception ex)
        {
            _logService.Error($"加载失败: {ex.Message}");
        }
    }

    private void DeleteWorkflow()
    {
        if (string.IsNullOrWhiteSpace(SelectedSavedWorkflowName))
        {
            return;
        }

        try
        {
            var name = SelectedSavedWorkflowName;
            _workflowRepository.DeleteWorkflow(name);
            RefreshSavedWorkflowNames();
            SelectedSavedWorkflowName = string.Empty;
            _logService.Info($"已删除流程: {name}");
        }
        catch (Exception ex)
        {
            _logService.Error($"删除失败: {ex.Message}");
        }
    }

    private void ExportWorkflow()
    {
        if (string.IsNullOrWhiteSpace(SelectedSavedWorkflowName))
        {
            return;
        }

        try
        {
            var workflow = _workflowRepository.LoadWorkflow(SelectedSavedWorkflowName);
            if (workflow == null)
            {
                _logService.Error("导出失败: 无法加载流程");
                return;
            }

            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Title = "导出流程",
                Filter = "流程文件 (*.json)|*.json",
                DefaultExt = ".json",
                FileName = workflow.Name
            };

            if (dialog.ShowDialog() == true)
            {
                var workflowData = new WorkflowData
                {
                    Id = workflow.Id,
                    Name = workflow.Name,
                    Description = workflow.Description,
                    Steps = workflow.Steps
                };

                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                var json = JsonSerializer.Serialize(workflowData, options);
                System.IO.File.WriteAllText(dialog.FileName, json);
                _logService.Info($"流程已导出到: {dialog.FileName}");
            }
        }
        catch (Exception ex)
        {
            _logService.Error($"导出失败: {ex.Message}");
        }
    }

    private void ImportWorkflow()
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Title = "导入流程",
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
                    var workflow = new Workflow
                    {
                        Id = string.IsNullOrEmpty(workflowData.Id) ? Guid.NewGuid().ToString() : workflowData.Id,
                        Name = string.IsNullOrEmpty(workflowData.Name) ? System.IO.Path.GetFileNameWithoutExtension(dialog.FileName) : workflowData.Name,
                        Description = workflowData.Description ?? "",
                        Steps = workflowData.Steps
                    };

                    _workflowRepository.SaveWorkflow(workflow);
                    RefreshSavedWorkflowNames();
                    SelectedSavedWorkflowName = workflow.Name;
                    _logService.Info($"流程已导入: {workflow.Name}");
                }
            }
            catch (Exception ex)
            {
                _logService.Error($"导入失败: {ex.Message}");
            }
        }
    }

    private void NewWorkflow()
    {
        var result = _dialogService.ShowNewWorkflowDialog(string.Empty, string.Empty);
        if (!result.HasValue || !result.Value.Result) return;

        while (_workflowRepository.WorkflowExists(result.Value.WorkflowName))
        {
            _logService.Warn("该流程名称已存在，请使用其他名称");
            result = _dialogService.ShowNewWorkflowDialog(string.Empty, result.Value.WorkflowDescription);
            if (!result.HasValue || !result.Value.Result) return;
        }

        WorkflowName = result.Value.WorkflowName;
        WorkflowDescription = result.Value.WorkflowDescription;
        SelectedSavedWorkflowName = string.Empty;
        Steps.Clear();
        SelectedStep = null;
        UpdateStepIndices();
        _hasUnsavedChanges = false;
        ((DelegateCommand)ExecuteWorkflowCommand).RaiseCanExecuteChanged();
        ((DelegateCommand)CopyWorkflowCommand).RaiseCanExecuteChanged();
        ((DelegateCommand)SaveWorkflowCommand).RaiseCanExecuteChanged();
        RefreshSavedWorkflowNames();
        _logService.Info("已创建新流程");
    }

    private void CopyWorkflow()
    {
        if (Steps.Count == 0) return;

        var originalName = WorkflowName;
        var suggestedName = string.IsNullOrWhiteSpace(originalName) ? "Workflow_copy" : originalName + "_copy";

        var result = _dialogService.ShowNewWorkflowDialog(suggestedName, WorkflowDescription);
        if (!result.HasValue || !result.Value.Result) return;

        while (_workflowRepository.WorkflowExists(result.Value.WorkflowName))
        {
            _logService.Warn("该流程名称已存在，请使用其他名称");
            result = _dialogService.ShowNewWorkflowDialog(suggestedName, WorkflowDescription);
            if (!result.HasValue || !result.Value.Result) return;
        }

        var newName = result.Value.WorkflowName;
        var newDescription = result.Value.WorkflowDescription;

        var newSteps = new ObservableCollection<WorkflowStep>();
        foreach (var step in Steps)
        {
            StepConfigBase? clonedConfig = null;
            if (step.Config != null)
            {
                var options = new JsonSerializerOptions { WriteIndented = false };
                var json = JsonSerializer.Serialize(step.Config, step.Config.GetType(), options);
                clonedConfig = (StepConfigBase?)JsonSerializer.Deserialize(json, step.Config.GetType(), options);
            }

            var clonedParameters = step.Parameters.Select(p => new StepParameter { Name = p.Name, Value = p.Value }).ToList();

            var newStep = new WorkflowStep
            {
                Name = step.Name,
                StepType = step.StepType,
                Config = clonedConfig,
                Parameters = clonedParameters,
                StepIndex = step.StepIndex
            };
            newSteps.Add(newStep);
        }

        WorkflowName = newName;
        WorkflowDescription = newDescription;
        Steps = newSteps;
        SelectedStep = newSteps.FirstOrDefault();
        SelectedSavedWorkflowName = string.Empty;
        UpdateStepIndices();
        ((DelegateCommand)ExecuteWorkflowCommand).RaiseCanExecuteChanged();
        ((DelegateCommand)CopyWorkflowCommand).RaiseCanExecuteChanged();
        ((DelegateCommand)SaveWorkflowCommand).RaiseCanExecuteChanged();
        ((DelegateCommand)RemoveStepCommand).RaiseCanExecuteChanged();
        RefreshSavedWorkflowNames();
        _logService.Info($"已复制流程: {originalName} -> {newName}");
    }

    private void ClearLog()
    {
        _logService.ClearLog();
    }

    private void SaveLog()
    {
        _logService.Info("保存日志");
        _logService.SaveLog();
    }

    private class WorkflowData
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<WorkflowStep> Steps { get; set; } = new();
    }
}
