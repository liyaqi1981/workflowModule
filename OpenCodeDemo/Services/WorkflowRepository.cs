using MySqlConnector;
using OpenCodeDemo.Steps.Models;
using SqlSugar;
using System.IO;

namespace OpenCodeDemo.Services;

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
        try
        {
            var dbType = AppConfig.DbType.ToLower() switch
            {
                "mysql" => DbType.MySql,
                _ => DbType.Sqlite
            };

            var connectionString = AppConfig.DbConnectionString;
            var isMySql = dbType == DbType.MySql;

            if (isMySql && !string.IsNullOrWhiteSpace(connectionString))
            {
                var builder = new MySqlConnectionStringBuilder(connectionString)
                {
                    Port = (uint)AppConfig.DbPort
                };
                connectionString = builder.ConnectionString;

                CreateMySqlDatabaseIfNotExists(connectionString);

                _db = new SqlSugarClient(new ConnectionConfig
                {
                    ConnectionString = connectionString,
                    DbType = dbType,
                    IsAutoCloseConnection = true
                });
            }
            else
            {
                var sqliteConnStr = string.IsNullOrWhiteSpace(connectionString)
                    ? AppConfig.GetDefaultSqliteConnectionString()
                    : connectionString;

                _db = new SqlSugarClient(new ConnectionConfig
                {
                    ConnectionString = sqliteConnStr,
                    DbType = DbType.Sqlite,
                    IsAutoCloseConnection = true
                });
            }

            Initialize();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"���ݿ�����ʧ��: {ex.Message}", ex);
        }
    }

    private void CreateMySqlDatabaseIfNotExists(string connectionString)
    {
        var builder = new MySqlConnectionStringBuilder(connectionString);
        var dbName = builder.Database;

        if (string.IsNullOrWhiteSpace(dbName))
            return;

        builder.Database = "";
        using var conn = new MySqlConnection(builder.ConnectionString);
        conn.Open();

        var cmd = new MySqlCommand($"CREATE DATABASE IF NOT EXISTS `{dbName}` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;", conn);
        cmd.ExecuteNonQuery();
    }

    public void Initialize()
    {
        _db.CodeFirst.InitTables<WorkflowRecord>();
    }

    public List<string> GetAllWorkflowNames()
    {
        return _db.Queryable<WorkflowRecord>()
            .OrderByDescending(w => w.UpdatedAt)
            .Select(w => w.Name)
            .ToList();
    }

    public Workflow? LoadWorkflow(string name)
    {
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

        return workflow;
    }

    public void SaveWorkflow(Workflow workflow)
    {
        var stepsDto = new WorkflowStepsDto
        {
            Id = workflow.Id,
            Description = workflow.Description,
            Steps = workflow.Steps
        };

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
    }

    public void DeleteWorkflow(string name)
    {
        _db.Deleteable<WorkflowRecord>()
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
