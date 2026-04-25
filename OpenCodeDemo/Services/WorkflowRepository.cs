using Microsoft.Data.Sqlite;
using OpenCodeDemo.Steps.Models;
using System.IO;
using System.Text.Json;

namespace OpenCodeDemo.Services;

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
    private readonly string _connectionString;

    public WorkflowRepository()
    {
        var appDataPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "OpenCodeDemo");
        Directory.CreateDirectory(appDataPath);
        var dbPath = Path.Combine(appDataPath, "workflows.db");
        _connectionString = $"Data Source={dbPath}";
        Initialize();
    }

    public void Initialize()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        var command = connection.CreateCommand();
        command.CommandText = @"
            CREATE TABLE IF NOT EXISTS Workflows (
                Id TEXT PRIMARY KEY,
                Name TEXT NOT NULL UNIQUE,
                Description TEXT,
                StepsJson TEXT NOT NULL,
                CreatedAt TEXT NOT NULL,
                UpdatedAt TEXT NOT NULL
            )";
        command.ExecuteNonQuery();
    }

    public List<string> GetAllWorkflowNames()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        var command = connection.CreateCommand();
        command.CommandText = "SELECT Name FROM Workflows ORDER BY UpdatedAt DESC";
        var names = new List<string>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            names.Add(reader.GetString(0));
        }
        return names;
    }

    public Workflow? LoadWorkflow(string name)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        var command = connection.CreateCommand();
        command.CommandText = "SELECT StepsJson FROM Workflows WHERE Name = @name";
        command.Parameters.AddWithValue("@name", name);
        var json = command.ExecuteScalar() as string;
        if (string.IsNullOrEmpty(json))
            return null;

        var workflow = new Workflow { Name = name };
        var stepsData = JsonSerializer.Deserialize<WorkflowStepsDto>(json);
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
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        var command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO Workflows (Id, Name, Description, StepsJson, CreatedAt, UpdatedAt)
            VALUES (@id, @name, @description, @stepsJson, @createdAt, @updatedAt)
            ON CONFLICT(Name) DO UPDATE SET
                Id = @id,
                Description = @description,
                StepsJson = @stepsJson,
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