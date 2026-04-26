using FluentAssertions;
using OpenCodeDemo.Steps.Factory;
using OpenCodeDemo.Steps.Models;

namespace OpenCodeDemo.Tests;

public class StepConfigFactoryTests
{
    [Fact]
    public void CreateDefaultConfig_WithDelayStepType_ReturnsDelayConfig()
    {
        var config = StepConfigFactory.CreateDefaultConfig("Delay");

        config.Should().BeOfType<DelayStepConfig>();
    }

    [Fact]
    public void CreateDefaultConfig_WithMessageBoxStepType_ReturnsMessageBoxConfig()
    {
        var config = StepConfigFactory.CreateDefaultConfig("MessageBox");

        config.Should().BeOfType<MessageBoxStepConfig>();
    }

    [Fact]
    public void CreateDefaultConfig_WithReadFileStepType_ReturnsReadFileConfig()
    {
        var config = StepConfigFactory.CreateDefaultConfig("ReadFile");

        config.Should().BeOfType<ReadFileStepConfig>();
    }

    [Fact]
    public void CreateDefaultConfig_WithWriteFileStepType_ReturnsWriteFileConfig()
    {
        var config = StepConfigFactory.CreateDefaultConfig("WriteFile");

        config.Should().BeOfType<WriteFileStepConfig>();
    }

    [Fact]
    public void CreateDefaultConfig_WithCvFindDotsStepType_ReturnsCvFindDotsConfig()
    {
        var config = StepConfigFactory.CreateDefaultConfig("CvFindDots");

        config.Should().BeOfType<CvFindDotsStepConfig>();
    }

    [Fact]
    public void CreateDefaultConfig_WithPGSwitchStepType_ReturnsPGSwitchConfig()
    {
        var config = StepConfigFactory.CreateDefaultConfig("PGSwitch");

        config.Should().BeOfType<PGSwitchStepConfig>();
    }

    [Fact]
    public void CreateDefaultConfig_WithGetDataStepType_ReturnsGetDataConfig()
    {
        var config = StepConfigFactory.CreateDefaultConfig("GetData");

        config.Should().BeOfType<GetDataStepConfig>();
    }

    [Fact]
    public void CreateDefaultConfig_WithImageProcessStepType_ReturnsImageProcessConfig()
    {
        var config = StepConfigFactory.CreateDefaultConfig("ImageProcess");

        config.Should().BeOfType<ImageProcessStepConfig>();
    }

    [Fact]
    public void CreateDefaultConfig_WithWorkflowSequenceStepType_ReturnsWorkflowSequenceConfig()
    {
        var config = StepConfigFactory.CreateDefaultConfig("WorkflowSequence");

        config.Should().BeOfType<WorkflowSequenceStepConfig>();
    }

    [Fact]
    public void CreateDefaultConfig_WithUnknownStepType_ThrowsNotSupportedException()
    {
        var action = () => StepConfigFactory.CreateDefaultConfig("UnknownType");

        action.Should().Throw<NotSupportedException>();
    }

    [Fact]
    public void CreateConfig_WithStepWithNullConfig_CreatesConfigFromParameters()
    {
        var step = new WorkflowStep
        {
            StepType = "Delay",
            Parameters = new List<StepParameter> { new StepParameter { Name = "Delay", Value = "2000" } }
        };

        var config = StepConfigFactory.CreateConfig(step);

        config.Should().BeOfType<DelayStepConfig>();
        ((DelayStepConfig)config).Delay.Should().Be(2000);
    }

    [Fact]
    public void CreateConfig_WithStepWithExistingConfig_CopiesConfig()
    {
        var step = new WorkflowStep
        {
            StepType = "Delay",
            Config = new DelayStepConfig { Delay = 3000 }
        };

        var config = StepConfigFactory.CreateConfig(step);

        config.Should().BeOfType<DelayStepConfig>();
        ((DelayStepConfig)config).Delay.Should().Be(3000);
    }

    [Fact]
    public void UpdateStepFromConfig_UpdatesStepParameters()
    {
        var config = new DelayStepConfig { Delay = 5000 };
        var step = new WorkflowStep
        {
            StepType = "Delay",
            Parameters = new List<StepParameter>()
        };

        StepConfigFactory.UpdateStepFromConfig(config, step);

        step.Parameters.Should().Contain(p => p.Name == "Delay" && p.Value == "5000");
        step.Parameters.Should().Contain(p => p.Name == "ContinueOnError");
    }

    [Fact]
    public void UpdateStepFromConfig_UpdatesExistingParameterValues()
    {
        var config = new DelayStepConfig { Delay = 5000, ContinueOnError = false };
        var step = new WorkflowStep
        {
            StepType = "Delay",
            Parameters = new List<StepParameter>
            {
                new StepParameter { Name = "Delay", Value = "1000" },
                new StepParameter { Name = "ContinueOnError", Value = "True" }
            }
        };

        StepConfigFactory.UpdateStepFromConfig(config, step);

        var delayParam = step.Parameters.First(p => p.Name == "Delay");
        delayParam.Value.Should().Be("5000");

        var continueParam = step.Parameters.First(p => p.Name == "ContinueOnError");
        continueParam.Value.Should().Be("False");
    }

    [Fact]
    public void CreateDefaultConfig_DelayConfig_HasDefaultDelayOf1000()
    {
        var config = StepConfigFactory.CreateDefaultConfig("Delay");

        ((DelayStepConfig)config).Delay.Should().Be(1000);
    }

    [Fact]
    public void CreateDefaultConfig_WorkflowSequenceConfig_HasCorrectDefaults()
    {
        var config = StepConfigFactory.CreateDefaultConfig("WorkflowSequence");

        var wfConfig = (WorkflowSequenceStepConfig)config;
        wfConfig.DelayMs.Should().Be(500);
        wfConfig.DataSourceType.Should().Be("CameraCapture");
        wfConfig.PGModel.Should().Be("SimPG-V1");
        wfConfig.CameraModel.Should().Be("SimCamera-V1");
    }
}

public class StepConfigModelTests
{
    [Fact]
    public void DelayStepConfig_DefaultValues()
    {
        var config = new DelayStepConfig();

        config.Delay.Should().Be(1000);
        config.ContinueOnError.Should().BeTrue();
        config.StepType.Should().Be("Delay");
    }

    [Fact]
    public void MessageBoxStepConfig_DefaultValues()
    {
        var config = new MessageBoxStepConfig();

        config.Message.Should().BeEmpty();
        config.ContinueOnError.Should().BeTrue();
        config.StepType.Should().Be("MessageBox");
    }

    [Fact]
    public void ReadFileStepConfig_DefaultValues()
    {
        var config = new ReadFileStepConfig();

        config.FilePath.Should().BeEmpty();
        config.ContinueOnError.Should().BeTrue();
        config.StepType.Should().Be("ReadFile");
    }

    [Fact]
    public void WriteFileStepConfig_DefaultValues()
    {
        var config = new WriteFileStepConfig();

        config.FilePath.Should().BeEmpty();
        config.Content.Should().BeEmpty();
        config.ContinueOnError.Should().BeTrue();
        config.StepType.Should().Be("WriteFile");
    }

    [Fact]
    public void CvFindDotsStepConfig_DefaultValues()
    {
        var config = new CvFindDotsStepConfig();

        config.ImagePath.Should().BeEmpty();
        config.CfgJson.Should().BeEmpty();
        config.PositionPath.Should().BeEmpty();
        config.ContinueOnError.Should().BeTrue();
        config.StepType.Should().Be("CvFindDots");
    }

    [Fact]
    public void PGSwitchStepConfig_DefaultValues()
    {
        var config = new PGSwitchStepConfig();

        config.PGModel.Should().Be("SimPG-V1");
        config.Operation.Should().Be("CutImageByName");
        config.ImageName.Should().BeEmpty();
        config.ContinueOnError.Should().BeTrue();
        config.StepType.Should().Be("PGSwitch");
    }

    [Fact]
    public void GetDataStepConfig_DefaultValues()
    {
        var config = new GetDataStepConfig();

        config.SourceType.Should().Be("CameraCapture");
        config.CameraModel.Should().Be("SimCamera-V1");
        config.CameraId.Should().Be("cam0");
        config.ExposureTime.Should().Be(1000);
        config.ImagePath.Should().BeEmpty();
        config.SourceStepId.Should().BeEmpty();
        config.ContinueOnError.Should().BeTrue();
        config.StepType.Should().Be("GetData");
    }

    [Fact]
    public void GetDataStepConfig_GetSourceTypeEnum_ReturnsCorrectEnum()
    {
        var config = new GetDataStepConfig { SourceType = "LoadImage" };
        config.GetSourceTypeEnum().Should().Be(DataSourceType.LoadImage);

        config.SourceType = "PreviousStep";
        config.GetSourceTypeEnum().Should().Be(DataSourceType.PreviousStep);

        config.SourceType = "CameraCapture";
        config.GetSourceTypeEnum().Should().Be(DataSourceType.CameraCapture);

        config.SourceType = "Unknown";
        config.GetSourceTypeEnum().Should().Be(DataSourceType.CameraCapture);
    }

    [Fact]
    public void ImageProcessStepConfig_DefaultValues()
    {
        var config = new ImageProcessStepConfig();

        config.AlgorithmName.Should().Be("BlobDetect");
        config.ParamPath.Should().BeEmpty();
        config.IsAsync.Should().BeFalse();
        config.ContinueOnError.Should().BeTrue();
        config.StepType.Should().Be("ImageProcess");
    }

    [Fact]
    public void WorkflowSequenceStepConfig_DefaultValues()
    {
        var config = new WorkflowSequenceStepConfig();

        config.PGModel.Should().Be("SimPG-V1");
        config.PGOperation.Should().Be("CutImageByName");
        config.ImageName.Should().BeEmpty();
        config.DelayMs.Should().Be(500);
        config.DataSourceType.Should().Be("CameraCapture");
        config.CameraModel.Should().Be("SimCamera-V1");
        config.CameraId.Should().Be("cam0");
        config.ExposureTime.Should().Be(1000);
        config.AlgorithmName.Should().Be("BlobDetect");
        config.SourceStepId.Should().BeEmpty();
        config.IsAsync.Should().BeFalse();
        config.ContinueOnError.Should().BeTrue();
        config.StepType.Should().Be("WorkflowSequence");
    }

    [Fact]
    public void WorkflowSequenceStepConfig_HelperMethods()
    {
        var config = new WorkflowSequenceStepConfig();

        config.DataSourceType = "CameraCapture";
        config.IsCameraCapture().Should().BeTrue();
        config.IsLoadImage().Should().BeFalse();
        config.IsPreviousStep().Should().BeFalse();

        config.DataSourceType = "LoadImage";
        config.IsCameraCapture().Should().BeFalse();
        config.IsLoadImage().Should().BeTrue();
        config.IsPreviousStep().Should().BeFalse();

        config.DataSourceType = "PreviousStep";
        config.IsCameraCapture().Should().BeFalse();
        config.IsLoadImage().Should().BeFalse();
        config.IsPreviousStep().Should().BeTrue();
    }

    [Fact]
    public void StepConfigBase_ContinueOnError_DefaultIsTrue()
    {
        var config = new DelayStepConfig();

        config.ContinueOnError.Should().BeTrue();
    }

    [Fact]
    public void StepConfigBase_ContinueOnError_CanBeSetToFalse()
    {
        var config = new DelayStepConfig { ContinueOnError = false };

        config.ContinueOnError.Should().BeFalse();
    }

    [Fact]
    public void StepConfigBase_PropertyChanged_RaisesEvent()
    {
        var config = new DelayStepConfig();
        var changed = false;
        config.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == "Delay")
                changed = true;
        };

        config.Delay = 2000;

        changed.Should().BeTrue();
    }
}