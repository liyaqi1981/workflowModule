using Microsoft.Data.Sqlite;
using OpenCodeDemo.Steps.Models;
using SqlSugar;
using System.IO;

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
    bool WorkflowExists(string name);
}

[SugarTable("Workflows")]
public class WorkflowRecord
{
    [SugarColumn(ColumnName = "Id", IsPrimaryKey = true)]
    public string Id { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "Name", IsNullable = false)]
    public string Name { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "Description")]
    public string? Description { get; set; }

    [SugarColumn(ColumnName = "StepsJson", ColumnDataType = "text")]
    public string StepsJson { get; set; } = "[]";

    [SugarColumn(ColumnName = "CreatedAt")]
    public DateTime CreatedAt { get; set; }

    [SugarColumn(ColumnName = "UpdatedAt")]
    public DateTime UpdatedAt { get; set; }
}

public class WorkflowRepository : IWorkflowRepository
{
    private readonly ISqlSugarClient _db;

    public WorkflowRepository()
    {
        var dbType = AppConfig.DbType.ToLower() switch
        {
            "mysql" => DbType.MySql,
            _ => DbType.Sqlite
        };

        var connectionString = string.IsNullOrWhiteSpace(AppConfig.DbConnectionString)
            ? AppConfig.GetDefaultSqliteConnectionString()
            : AppConfig.DbConnectionString;

        _db = new SqlSugarClient(new ConnectionConfig
        {
            ConnectionString = connectionString,
            DbType = dbType,
            IsAutoCloseConnection = true
        });

        Initialize();
    }

    public void Initialize()
    {
        _db.CodeFirst.InitTables<WorkflowRecord>();
        connection.Open();
        var command = connection.CreateCommand();
        command.CommandText = @"
            CREATE TABLE IF NOT EXISTS Workflows (
        return _db.Queryable<WorkflowRecord>()
            .OrderByDescending(w => w.UpdatedAt)
            .Select(w => w.Name)
            .ToList();
                CreatedAt TEXT NOT NULL,
                UpdatedAt TEXT NOT NULL
            )";
        command.ExecuteNonQuery();
        var record = _db.Queryable<WorkflowRecord>()
            .Where(w => w.Name == name)
            .First();

        if (record == null) return null;

        var workflow = new Workflow
        {
            Id = record.Id,
            Name = record.Name,
            Description = record.Description ?? ""
        };
        var names = new List<string>();
        try
        {
            var stepsData = System.Text.Json.JsonSerializer.Deserialize<WorkflowStepsDto>(record.StepsJson);
            if (stepsData != null)
            {
                workflow.Description = stepsData.Description ?? workflow.Description;
                workflow.Steps = stepsData.Steps ?? new List<WorkflowStep>();
            }
        }
        catch
        {
        }

    public Workflow? LoadWorkflow(string name)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        var command = connection.CreateCommand();
        var stepsDto = new WorkflowStepsDto
        {
            Id = workflow.Id,
            Description = workflow.Description,
            Steps = workflow.Steps
    public void SaveWorkflow(Workflow workflow)

        var record = new WorkflowRecord
        {
            Id = workflow.Id,
            Name = workflow.Name,
            Description = workflow.Description,
            StepsJson = System.Text.Json.JsonSerializer.Serialize(stepsDto),
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        var existing = _db.Queryable<WorkflowRecord>()
            .Where(w => w.Name == workflow.Name)
            .First();

        if (existing != null)
        {
            record.CreatedAt = existing.CreatedAt;
            _db.Updateable(record).ExecuteCommand();
        }
        else
        {
            _db.Insertable(record).ExecuteCommand();
        }
    }

    public bool WorkflowExists(string name)
    {
        return _db.Queryable<WorkflowRecord>()
            .Where(w => w.Name == name)
            .Any();
        command.CommandText = @"
            INSERT INTO Workflows (Id, Name, Description, StepsJson, CreatedAt, UpdatedAt)
            VALUES (@id, @name, @description, @stepsJson, @createdAt, @updatedAt)
            ON CONFLICT(Name) DO UPDATE SET
        _db.Deleteable<WorkflowRecord>()
            .Where(w => w.Name == name)
            .ExecuteCommand();
                UpdatedAt = @updatedAt";
        command.Parameters.AddWithValue("@id", workflow.Id);
        command.Parameters.AddWithValue("@name", workflow.Name);
        command.Parameters.AddWithValue("@description", workflow.Description ?? "");
        var stepsDto = new WorkflowStepsDto
        {
            Id = workflow.Id,
            Description = workflow.Description,
            Steps = workflow.Steps
        };
        command.Parameters.AddWithValue("@stepsJson", JsonSerializer.Serialize(stepsDto));
        command.Parameters.AddWithValue("@createdAt", DateTime.Now.ToString("O"));
        command.Parameters.AddWithValue("@updatedAt", DateTime.Now.ToString("O"));
        command.ExecuteNonQuery();
    }

    public void DeleteWorkflow(string name)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Workflows WHERE Name = @name";
        command.Parameters.AddWithValue("@name", name);
        command.ExecuteNonQuery();
    }

    private class WorkflowStepsDto
    {
        public string? Id { get; set; }
        public string? Description { get; set; }
        public List<WorkflowStep> Steps { get; set; } = new();
    }
}
