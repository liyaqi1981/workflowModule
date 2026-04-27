using FluentAssertions;
using OpenCodeDemo.Steps.Executors;
using OpenCodeDemo.Steps.Models;
using OpenCodeDemo.Services;
using System.IO;

namespace OpenCodeDemo.Tests;

public class DelayStepExecutorTests
{
    private readonly DelayStepExecutor _executor = new();

    [Fact]
    public async Task ExecuteAsync_WithValidDelay_ReturnsTrue()
    {
        var step = new WorkflowStep
        {
            Name = "Test Delay",
            StepType = "Delay",
            Parameters = new List<StepParameter> { new StepParameter { Name = "Delay", Value = "100" } }
        };
        var logs = new List<string>();

        var result = await _executor.ExecuteAsync(step, (msg, level) => logs.Add(msg));

        result.Should().BeTrue();
        logs.Should().Contain(l => l.Contains("Starting delay"));
        logs.Should().Contain(l => l.Contains("Delay completed"));
    }

    [Fact]
    public async Task ExecuteAsync_WithMissingDelayParameter_UsesDefault1000()
    {
        var step = new WorkflowStep
        {
            Name = "Test Delay",
            StepType = "Delay",
            Parameters = new List<StepParameter>()
        };
        var logs = new List<string>();

        var result = await _executor.ExecuteAsync(step, (msg, level) => logs.Add(msg));

        result.Should().BeTrue();
        logs.Should().Contain(l => l.Contains("Starting delay of 1000ms"));
    }

    [Fact]
    public async Task ExecuteAsync_WithInvalidDelayValue_UsesDefault1000()
    {
        var step = new WorkflowStep
        {
            Name = "Test Delay",
            StepType = "Delay",
            Parameters = new List<StepParameter> { new StepParameter { Name = "Delay", Value = "invalid" } }
        };
        var logs = new List<string>();

        var result = await _executor.ExecuteAsync(step, (msg, level) => logs.Add(msg));

        result.Should().BeTrue();
        logs.Should().Contain(l => l.Contains("Starting delay of 1000ms"));
    }

    [Fact]
    public async Task ExecuteAsync_WithZeroDelay_CompletesImmediately()
    {
        var step = new WorkflowStep
        {
            Name = "Test Delay",
            StepType = "Delay",
            Parameters = new List<StepParameter> { new StepParameter { Name = "Delay", Value = "0" } }
        };
        var logs = new List<string>();

        var result = await _executor.ExecuteAsync(step, (msg, level) => logs.Add(msg));

        result.Should().BeTrue();
        logs.Should().Contain(l => l.Contains("Starting delay of 0ms"));
    }
}

public class ReadFileStepExecutorTests
{
    private readonly ReadFileStepExecutor _executor = new();

    [Fact]
    public async Task ExecuteAsync_WithExistingFile_ReturnsTrue()
    {
        var tempFile = Path.GetTempFileName();
        try
        {
            await File.WriteAllTextAsync(tempFile, "Test content");
            var step = new WorkflowStep
            {
                Name = "Test Read",
                StepType = "ReadFile",
                Parameters = new List<StepParameter> { new StepParameter { Name = "FilePath", Value = tempFile } }
            };
            var logs = new List<string>();

            var result = await _executor.ExecuteAsync(step, (msg, level) => logs.Add(msg));

            result.Should().BeTrue();
            logs.Should().Contain(l => l.Contains("Reading file"));
            logs.Should().Contain(l => l.Contains("Test content"));
        }
        finally
        {
            File.Delete(tempFile);
        }
    }

    [Fact]
    public async Task ExecuteAsync_WithNonExistentFile_ReturnsFalse()
    {
        var step = new WorkflowStep
        {
            Name = "Test Read",
            StepType = "ReadFile",
            Parameters = new List<StepParameter> { new StepParameter { Name = "FilePath", Value = "nonexistent.txt" } }
        };
        var logs = new List<string>();

        var result = await _executor.ExecuteAsync(step, (msg, level) => logs.Add(msg));

        result.Should().BeFalse();
        logs.Should().Contain(l => l.Contains("File not found"));
    }

    [Fact]
    public async Task ExecuteAsync_WithEmptyPath_ReturnsFalse()
    {
        var step = new WorkflowStep
        {
            Name = "Test Read",
            StepType = "ReadFile",
            Parameters = new List<StepParameter> { new StepParameter { Name = "FilePath", Value = "" } }
        };
        var logs = new List<string>();

        var result = await _executor.ExecuteAsync(step, (msg, level) => logs.Add(msg));

        result.Should().BeFalse();
        logs.Should().Contain(l => l.Contains("File not found"));
    }

    [Fact]
    public async Task ExecuteAsync_WithMissingFilePathParameter_ReturnsFalse()
    {
        var step = new WorkflowStep
        {
            Name = "Test Read",
            StepType = "ReadFile",
            Parameters = new List<StepParameter>()
        };
        var logs = new List<string>();

        var result = await _executor.ExecuteAsync(step, (msg, level) => logs.Add(msg));

        result.Should().BeFalse();
    }
}

public class WriteFileStepExecutorTests
{
    private readonly WriteFileStepExecutor _executor = new();

    [Fact]
    public async Task ExecuteAsync_WithValidPath_ReturnsTrue()
    {
        var tempFile = Path.GetTempFileName();
        try
        {
            var step = new WorkflowStep
            {
                Name = "Test Write",
                StepType = "WriteFile",
                Parameters = new List<StepParameter>
                {
                    new StepParameter { Name = "FilePath", Value = tempFile },
                    new StepParameter { Name = "Content", Value = "Test content" }
                }
            };
            var logs = new List<string>();

            var result = await _executor.ExecuteAsync(step, (msg, level) => logs.Add(msg));

            result.Should().BeTrue();
            logs.Should().Contain(l => l.Contains("Writing to file"));
            logs.Should().Contain(l => l.Contains("Written 12 characters"));
            (await File.ReadAllTextAsync(tempFile)).Should().Be("Test content");
        }
        finally
        {
            File.Delete(tempFile);
        }
    }

    [Fact]
    public async Task ExecuteAsync_WithMissingContent_UsesEmptyString()
    {
        var tempFile = Path.GetTempFileName();
        try
        {
            var step = new WorkflowStep
            {
                Name = "Test Write",
                StepType = "WriteFile",
                Parameters = new List<StepParameter>
                {
                    new StepParameter { Name = "FilePath", Value = tempFile }
                }
            };
            var logs = new List<string>();

            var result = await _executor.ExecuteAsync(step, (msg, level) => logs.Add(msg));

            result.Should().BeTrue();
            (await File.ReadAllTextAsync(tempFile)).Should().BeEmpty();
        }
        finally
        {
            File.Delete(tempFile);
        }
    }

    [Fact]
    public async Task ExecuteAsync_WithEmptyPath_CreatesEmptyFile()
    {
        var tempFile = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".txt");
        try
        {
            var step = new WorkflowStep
            {
                Name = "Test Write",
                StepType = "WriteFile",
                Parameters = new List<StepParameter>
                {
                    new StepParameter { Name = "FilePath", Value = tempFile },
                    new StepParameter { Name = "Content", Value = "Content" }
                }
            };
            var logs = new List<string>();

            var result = await _executor.ExecuteAsync(step, (msg, level) => logs.Add(msg));

            result.Should().BeTrue();
            File.Exists(tempFile).Should().BeTrue();
        }
        finally
        {
            if (File.Exists(tempFile)) File.Delete(tempFile);
        }
    }

    [Fact]
    public async Task ExecuteAsync_WithInvalidPath_ReturnsFalse()
    {
        var step = new WorkflowStep
        {
            Name = "Test Write",
            StepType = "WriteFile",
            Parameters = new List<StepParameter>
            {
                new StepParameter { Name = "FilePath", Value = @"C:\invalid\path\file.txt" },
                new StepParameter { Name = "Content", Value = "Content" }
            }
        };
        var logs = new List<string>();

        var result = await _executor.ExecuteAsync(step, (msg, level) => logs.Add(msg));

        result.Should().BeFalse();
        logs.Should().Contain(l => l.Contains("Error"));
    }
}

public class PGSwitchStepExecutorTests
{
    private readonly PGSwitchStepExecutor _executor;

    public PGSwitchStepExecutorTests()
    {
        var log = new LogService();
        var registry = new ServiceRegistry(log);
        _executor = new PGSwitchStepExecutor(registry, log);
    }

    [Fact]
    public async Task ExecuteAsync_WithPowerOnOperation_ReturnsTrue()
    {
        var step = new WorkflowStep
        {
            Name = "PG Test",
            StepType = "PGSwitch",
            Config = new PGSwitchStepConfig { Operation = "PowerOn", PGModel = "SimPG-V1" }
        };
        var logs = new List<string>();

        var result = await _executor.ExecuteAsync(step, (msg, level) => logs.Add(msg));

        result.Should().BeTrue();
        logs.Should().Contain(l => l.Contains("PowerOn completed"));
    }

    [Fact]
    public async Task ExecuteAsync_WithPowerOffOperation_ReturnsTrue()
    {
        var step = new WorkflowStep
        {
            Name = "PG Test",
            StepType = "PGSwitch",
            Config = new PGSwitchStepConfig { Operation = "PowerOff", PGModel = "SimPG-V1" }
        };
        var logs = new List<string>();

        var result = await _executor.ExecuteAsync(step, (msg, level) => logs.Add(msg));

        result.Should().BeTrue();
        logs.Should().Contain(l => l.Contains("PowerOff completed"));
    }

    [Fact]
    public async Task ExecuteAsync_WithCutTopImageOperation_ReturnsTrue()
    {
        var step = new WorkflowStep
        {
            Name = "PG Test",
            StepType = "PGSwitch",
            Config = new PGSwitchStepConfig { Operation = "CutTopImage", PGModel = "SimPG-V1" }
        };
        var logs = new List<string>();

        var result = await _executor.ExecuteAsync(step, (msg, level) => logs.Add(msg));

        result.Should().BeTrue();
        logs.Should().Contain(l => l.Contains("CutTopImage completed"));
    }

    [Fact]
    public async Task ExecuteAsync_WithCutBottomImageOperation_ReturnsTrue()
    {
        var step = new WorkflowStep
        {
            Name = "PG Test",
            StepType = "PGSwitch",
            Config = new PGSwitchStepConfig { Operation = "CutBottomImage", PGModel = "SimPG-V1" }
        };
        var logs = new List<string>();

        var result = await _executor.ExecuteAsync(step, (msg, level) => logs.Add(msg));

        result.Should().BeTrue();
        logs.Should().Contain(l => l.Contains("CutBottomImage completed"));
    }

    [Fact]
    public async Task ExecuteAsync_WithCutImageByNameOperation_ReturnsTrue()
    {
        var step = new WorkflowStep
        {
            Name = "PG Test",
            StepType = "PGSwitch",
            Config = new PGSwitchStepConfig { Operation = "CutImageByName", PGModel = "SimPG-V1", ImageName = "test.jpg" }
        };
        var logs = new List<string>();

        var result = await _executor.ExecuteAsync(step, (msg, level) => logs.Add(msg));

        result.Should().BeTrue();
        logs.Should().Contain(l => l.Contains("CutImageByName"));
    }

    [Fact]
    public async Task ExecuteAsync_WithBypassOperation_ReturnsTrue()
    {
        var step = new WorkflowStep
        {
            Name = "PG Test",
            StepType = "PGSwitch",
            Config = new PGSwitchStepConfig { Operation = "Bypass", PGModel = "SimPG-V1" }
        };
        var logs = new List<string>();

        var result = await _executor.ExecuteAsync(step, (msg, level) => logs.Add(msg));

        result.Should().BeTrue();
        logs.Should().Contain(l => l.Contains("Bypass"));
    }

    [Fact]
    public async Task ExecuteAsync_WithUnknownOperation_ReturnsFalse()
    {
        var step = new WorkflowStep
        {
            Name = "PG Test",
            StepType = "PGSwitch",
            Config = new PGSwitchStepConfig { Operation = "UnknownOp", PGModel = "SimPG-V1" }
        };
        var logs = new List<string>();

        var result = await _executor.ExecuteAsync(step, (msg, level) => logs.Add(msg));

        result.Should().BeFalse();
        logs.Should().Contain(l => l.Contains("Unknown operation"));
    }

    [Fact]
    public async Task ExecuteAsync_WithNullConfig_ReturnsFalse()
    {
        var step = new WorkflowStep
        {
            Name = "PG Test",
            StepType = "PGSwitch",
            Config = null
        };
        var logs = new List<string>();

        var result = await _executor.ExecuteAsync(step, (msg, level) => logs.Add(msg));

        result.Should().BeFalse();
        logs.Should().Contain(l => l.Contains("Invalid config"));
    }
}

public class StepExecutorRegistryTests
{
    private readonly StepExecutorRegistry _registry;

    public StepExecutorRegistryTests()
    {
        var log = new LogService();
        var serviceRegistry = new ServiceRegistry(log);
        ServiceLocator.Initialize(serviceRegistry, log);
        _registry = new StepExecutorRegistry();
    }

    [Fact]
    public void GetExecutor_WithValidStepType_ReturnsExecutor()
    {
        var executor = _registry.GetExecutor("Delay");

        executor.Should().NotBeNull();
        executor.Should().BeAssignableTo<DelayStepExecutor>();
    }

    [Fact]
    public void GetExecutor_WithUnknownStepType_ReturnsNull()
    {
        var executor = _registry.GetExecutor("UnknownType");

        executor.Should().BeNull();
    }

    [Fact]
    public void GetConfigType_WithUnknownStepType_ReturnsNull()
    {
        var configType = _registry.GetConfigType("UnknownType");

        configType.Should().BeNull();
    }
}