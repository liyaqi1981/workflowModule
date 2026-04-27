using FluentAssertions;
using OpenCodeDemo.Converters;
using OpenCodeDemo.Services;
using OpenCodeDemo.Steps.Models;
using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace OpenCodeDemo.Tests;

public class StepStatusToColorConverterTests
{
    private readonly StepStatusToColorConverter _converter = new();

    [Fact]
    public void Convert_SuccessStatus_ReturnsGreenBrush()
    {
        var result = _converter.Convert(StepStatus.Success, typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().BeOfType<SolidColorBrush>();
        ((SolidColorBrush)result).Color.Should().Be(Colors.Green);
    }

    [Fact]
    public void Convert_ErrorStatus_ReturnsOrangeBrush()
    {
        var result = _converter.Convert(StepStatus.Error, typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().BeOfType<SolidColorBrush>();
        ((SolidColorBrush)result).Color.Should().Be(Colors.Orange);
    }

    [Fact]
    public void Convert_RunningStatus_ReturnsDodgerBlueBrush()
    {
        var result = _converter.Convert(StepStatus.Running, typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().BeOfType<SolidColorBrush>();
        ((SolidColorBrush)result).Color.Should().Be(Colors.DodgerBlue);
    }

    [Fact]
    public void Convert_NoneStatus_ReturnsTransparentBrush()
    {
        var result = _converter.Convert(StepStatus.None, typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().BeOfType<SolidColorBrush>();
        ((SolidColorBrush)result).Color.Should().Be(Colors.Transparent);
    }

    [Fact]
    public void Convert_NonStepStatusValue_ReturnsTransparentBrush()
    {
        var result = _converter.Convert("invalid", typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().BeOfType<SolidColorBrush>();
        ((SolidColorBrush)result).Color.Should().Be(Colors.Transparent);
    }

    [Fact]
    public void Convert_NullValue_ReturnsTransparentBrush()
    {
        var result = _converter.Convert(null, typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().BeOfType<SolidColorBrush>();
        ((SolidColorBrush)result).Color.Should().Be(Colors.Transparent);
    }
}

public class StepStatusToTextConverterTests
{
    private readonly StepStatusToTextConverter _converter = new();

    [Fact]
    public void Convert_SuccessStatus_ReturnsOK()
    {
        var result = _converter.Convert(StepStatus.Success, typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().Be("OK");
    }

    [Fact]
    public void Convert_ErrorStatus_ReturnsNG()
    {
        var result = _converter.Convert(StepStatus.Error, typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().Be("NG");
    }

    [Fact]
    public void Convert_RunningStatus_ReturnsDots()
    {
        var result = _converter.Convert(StepStatus.Running, typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().Be("...");
    }

    [Fact]
    public void Convert_NoneStatus_ReturnsEmptyString()
    {
        var result = _converter.Convert(StepStatus.None, typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().Be(string.Empty);
    }

    [Fact]
    public void Convert_NonStepStatusValue_ReturnsEmptyString()
    {
        var result = _converter.Convert("invalid", typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().Be(string.Empty);
    }

    [Fact]
    public void Convert_NullValue_ReturnsEmptyString()
    {
        var result = _converter.Convert(null, typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().Be(string.Empty);
    }
}

public class LogLevelToColorConverterTests
{
    private readonly LogLevelToColorConverter _converter = new();

    [Fact]
    public void Convert_ErrorLevel_ReturnsRedBrush()
    {
        var result = _converter.Convert(StepLogLevel.ERROR, typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().BeOfType<SolidColorBrush>();
        ((SolidColorBrush)result).Color.Should().Be(Colors.Red);
    }

    [Fact]
    public void Convert_WarningLevel_ReturnsOrangeBrush()
    {
        var result = _converter.Convert(StepLogLevel.WARNING, typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().BeOfType<SolidColorBrush>();
        ((SolidColorBrush)result).Color.Should().Be(Colors.Orange);
    }

    [Fact]
    public void Convert_InfoLevel_ReturnsBlackBrush()
    {
        var result = _converter.Convert(StepLogLevel.INFO, typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().BeOfType<SolidColorBrush>();
        ((SolidColorBrush)result).Color.Should().Be(Colors.Black);
    }

    [Fact]
    public void Convert_DebugLevel_ReturnsGrayBrush()
    {
        var result = _converter.Convert(StepLogLevel.DEBUG, typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().BeOfType<SolidColorBrush>();
        ((SolidColorBrush)result).Color.Should().Be(Colors.Gray);
    }

    [Fact]
    public void Convert_NonLogLevelValue_ReturnsBlackBrush()
    {
        var result = _converter.Convert("invalid", typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().BeOfType<SolidColorBrush>();
        ((SolidColorBrush)result).Color.Should().Be(Colors.Black);
    }

    [Fact]
    public void Convert_NullValue_ReturnsBlackBrush()
    {
        var result = _converter.Convert(null, typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().BeOfType<SolidColorBrush>();
        ((SolidColorBrush)result).Color.Should().Be(Colors.Black);
    }
}

public class StepStatusToVisibilityConverterTests
{
    private readonly StepStatusToVisibilityConverter _converter = new();

    [Fact]
    public void Convert_NoneStatus_ReturnsCollapsed()
    {
        var result = _converter.Convert(StepStatus.None, typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().Be(Visibility.Collapsed);
    }

    [Fact]
    public void Convert_SuccessStatus_ReturnsVisible()
    {
        var result = _converter.Convert(StepStatus.Success, typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().Be(Visibility.Visible);
    }

    [Fact]
    public void Convert_ErrorStatus_ReturnsVisible()
    {
        var result = _converter.Convert(StepStatus.Error, typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().Be(Visibility.Visible);
    }

    [Fact]
    public void Convert_RunningStatus_ReturnsVisible()
    {
        var result = _converter.Convert(StepStatus.Running, typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().Be(Visibility.Visible);
    }

    [Fact]
    public void Convert_NonStepStatusValue_ReturnsCollapsed()
    {
        var result = _converter.Convert("invalid", typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().Be(Visibility.Collapsed);
    }

    [Fact]
    public void Convert_NullValue_ReturnsCollapsed()
    {
        var result = _converter.Convert(null, typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().Be(Visibility.Collapsed);
    }
}

public class DoubleToVisibilityConverterTests
{
    private readonly DoubleToVisibilityConverter _converter = new();

    [Fact]
    public void Convert_PositiveDouble_ReturnsVisible()
    {
        var result = _converter.Convert(100.5, typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().Be(Visibility.Visible);
    }

    [Fact]
    public void Convert_Zero_ReturnsCollapsed()
    {
        var result = _converter.Convert(0.0, typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().Be(Visibility.Collapsed);
    }

    [Fact]
    public void Convert_NegativeDouble_ReturnsCollapsed()
    {
        var result = _converter.Convert(-10.5, typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().Be(Visibility.Collapsed);
    }

    [Fact]
    public void Convert_NonDoubleValue_ReturnsCollapsed()
    {
        var result = _converter.Convert("invalid", typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().Be(Visibility.Collapsed);
    }

    [Fact]
    public void Convert_NullValue_ReturnsCollapsed()
    {
        var result = _converter.Convert(null, typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().Be(Visibility.Collapsed);
    }
}

public class NullToVisibilityConverterTests
{
    private readonly NullToVisibilityConverter _converter = new();

    [Fact]
    public void Convert_NullValue_ReturnsCollapsed()
    {
        var result = _converter.Convert(null, typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().Be(Visibility.Collapsed);
    }

    [Fact]
    public void Convert_NonNullValue_ReturnsVisible()
    {
        var result = _converter.Convert("value", typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().Be(Visibility.Visible);
    }

    [Fact]
    public void Convert_NullValue_WithInvertParameter_ReturnsVisible()
    {
        var result = _converter.Convert(null, typeof(object), "Invert", CultureInfo.InvariantCulture);

        result.Should().Be(Visibility.Visible);
    }

    [Fact]
    public void Convert_NonNullValue_WithInvertParameter_ReturnsCollapsed()
    {
        var result = _converter.Convert("value", typeof(object), "Invert", CultureInfo.InvariantCulture);

        result.Should().Be(Visibility.Collapsed);
    }

    [Fact]
    public void Convert_Zero_ReturnsVisible()
    {
        var result = _converter.Convert(0, typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().Be(Visibility.Visible);
    }

    [Fact]
    public void Convert_EmptyString_ReturnsVisible()
    {
        var result = _converter.Convert(string.Empty, typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().Be(Visibility.Visible);
    }
}

public class BoolToVisibilityConverterTests
{
    private readonly BoolToVisibilityConverter _converter = new();

    [Fact]
    public void Convert_TrueValue_ReturnsVisible()
    {
        var result = _converter.Convert(true, typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().Be(Visibility.Visible);
    }

    [Fact]
    public void Convert_FalseValue_ReturnsCollapsed()
    {
        var result = _converter.Convert(false, typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().Be(Visibility.Collapsed);
    }

    [Fact]
    public void Convert_NonBoolValue_ReturnsCollapsed()
    {
        var result = _converter.Convert("invalid", typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().Be(Visibility.Collapsed);
    }

    [Fact]
    public void Convert_NullValue_ReturnsCollapsed()
    {
        var result = _converter.Convert(null, typeof(object), null, CultureInfo.InvariantCulture);

        result.Should().Be(Visibility.Collapsed);
    }
}