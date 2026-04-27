using SqlSugar;
using OpenCodeDemo.Steps.Models;
using System.IO;
using System.Text.Json;

namespace OpenCodeDemo.Services;

[SugarTable("Workflows")]
public class WorkflowEntity
{
    [SugarColumn(ColumnName = "Id", IsPrimaryKey = true)]
    public string Id { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "Name", IsNullable = false)]
    public string Name { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "Description")]
    public string? Description { get; set; }

    [SugarColumn(ColumnName = "StepsJson")]
    public string StepsJson { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "CreatedAt")]
    public DateTime CreatedAt { get; set; }

    [SugarColumn(ColumnName = "UpdatedAt")]
    public DateTime UpdatedAt { get; set; }
}

public interface IWorkflowRepository
{
    void Initialize();
    List<string> GetAllWorkflowNames();
    Workflow? LoadWorkflow(string name);
    void SaveWorkflow(Workflow workflow);
    void DeleteWorkflow(string name);
}

public class WorkflowRepository : IWorkflowRepository
{
    private readonly SqlSugarClient _db;

    public WorkflowRepository()
    {
        var appDataPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "OpenCodeDemo");
        Directory.CreateDirectory(appDataPath);
        var dbPath = Path.Combine(appDataPath, "workflows.db");

        _db = new SqlSugarClient(new ConnectionConfig
        {
            ConnectionString = $"Data Source={dbPath}",
            DbType = DbType.Sqlite,
            IsAutoCloseConnection = true,
            InitKeyType = InitKeyType.Attribute
        });

        Initialize();
    }

    public void Initialize()
    {
        _db.CodeFirst.InitTables<WorkflowEntity>();
    }

    public List<string> GetAllWorkflowNames()
    {
        return _db.Queryable<WorkflowEntity>()
            .OrderByDescending(w => w.UpdatedAt)
            .Select(w => w.Name)
            .ToList();
    }

    public Workflow? LoadWorkflow(string name)
    {
        var entity = _db.Queryable<WorkflowEntity>()
            .Where(w => w.Name == name)
            .First();

        if (entity == null)
            return null;

        var workflow = new Workflow { Name = name };
        var stepsData = JsonSerializer.Deserialize<WorkflowStepsDto>(entity.StepsJson);
        if (stepsData != null)
        {
            workflow.Id = stepsData.Id ?? workflow.Id;
            workflow.Description = stepsData.Description ?? "";
            workflow.Steps = stepsData.Steps ?? new List<WorkflowStep>();
        }
        return workflow;
    }

    public void SaveWorkflow(Workflow workflow)
    {
        var existing = _db.Queryable<WorkflowEntity>()
            .Where(w => w.Name == workflow.Name)
            .First();

        var entity = new WorkflowEntity
        {
            Id = existing?.Id ?? workflow.Id,
            Name = workflow.Name,
            Description = workflow.Description,
            StepsJson = JsonSerializer.Serialize(new WorkflowStepsDto
            {
                Id = workflow.Id,
                Description = workflow.Description,
                Steps = workflow.Steps
            }),
            CreatedAt = existing?.CreatedAt ?? DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        if (existing != null)
        {
            _db.Updateable(entity).ExecuteCommand();
        }
        else
        {
            _db.Insertable(entity).ExecuteCommand();
        }
    }

    public void DeleteWorkflow(string name)
    {
        _db.Deleteable<WorkflowEntity>()
            .Where(w => w.Name == name)
            .ExecuteCommand();
    }

    private class WorkflowStepsDto
    {
        public string? Id { get; set; }
        public string? Description { get; set; }
        public List<WorkflowStep> Steps { get; set; } = new();
    }
}
