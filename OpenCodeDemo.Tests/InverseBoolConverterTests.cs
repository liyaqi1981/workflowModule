using FluentAssertions;
using OpenCodeDemo.Converters;

namespace OpenCodeDemo.Tests;

public class InverseBoolConverterTests
{
    [Fact]
    public void Convert_TrueValue_ReturnsFalse()
    {
        var converter = new InverseBoolConverter();

        var result = converter.Convert(true, typeof(bool), null, null);

        result.Should().Be(false);
    }

    [Fact]
    public void Convert_FalseValue_ReturnsTrue()
    {
        var converter = new InverseBoolConverter();

        var result = converter.Convert(false, typeof(bool), null, null);

        result.Should().Be(true);
    }

    [Fact]
    public void ConvertBack_TrueValue_ReturnsFalse()
    {
        var converter = new InverseBoolConverter();

        var result = converter.ConvertBack(true, typeof(bool), null, null);

        result.Should().Be(false);
    }

    [Fact]
    public void ConvertBack_FalseValue_ReturnsTrue()
    {
        var converter = new InverseBoolConverter();

        var result = converter.ConvertBack(false, typeof(bool), null, null);

        result.Should().Be(true);
    }
}