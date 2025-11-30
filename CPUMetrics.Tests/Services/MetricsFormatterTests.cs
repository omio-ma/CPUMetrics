using CPUMetrics.Models;
using CPUMetrics.Services;
using FluentAssertions;

namespace CPUMetrics.Tests.Services;

public class MetricsFormatterTests
{
    private readonly MetricsFormatter _formatter;

    public MetricsFormatterTests()
    {
        _formatter = new MetricsFormatter();
    }

    [Theory]
    [InlineData(0, "0.00 B")]
    [InlineData(500, "500.00 B")]
    [InlineData(1024, "1.00 KB")]
    [InlineData(1536, "1.50 KB")]
    [InlineData(1048576, "1.00 MB")]
    [InlineData(1073741824, "1.00 GB")]
    [InlineData(1099511627776, "1.00 TB")]
    [InlineData(2147483648, "2.00 GB")]
    public void FormatBytes_ReturnsCorrectFormat(long bytes, string expected)
    {
        var result = _formatter.FormatBytes(bytes);

        result.Should().Be(expected);
    }

    [Fact]
    public void FormatBytes_WithNegativeValue_ThrowsArgumentOutOfRangeException()
    {
        var act = () => _formatter.FormatBytes(-1);

        act.Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("bytes")
            .WithMessage("*Bytes must be non-negative*");
    }

    [Fact]
    public void FormatBytes_WithLargeValue_DoesNotExceedTB()
    {
        var largeValue = long.MaxValue;

        var result = _formatter.FormatBytes(largeValue);

        result.Should().EndWith("TB");
    }

    [Fact]
    public void FormatSystemMetrics_WithNullMetrics_ThrowsArgumentNullException()
    {
        var act = () => _formatter.FormatSystemMetrics(null!);

        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("metrics");
    }

    [Fact]
    public void FormatSystemMetrics_WithNullMemory_ThrowsArgumentException()
    {
        var metrics = new SystemMetrics
        {
            CpuUsage = 50,
            Memory = null!
        };

        var act = () => _formatter.FormatSystemMetrics(metrics);

        act.Should().Throw<ArgumentException>()
            .WithParameterName("metrics")
            .WithMessage("*Memory information is required*");
    }

    [Fact]
    public void FormatSystemMetrics_WithValidMetrics_ReturnsFormattedString()
    {
        var metrics = new SystemMetrics
        {
            CpuUsage = 45.67,
            Memory = new MemoryInfo
            {
                TotalMemory = 16L * 1024 * 1024 * 1024,
                UsedMemory = 8L * 1024 * 1024 * 1024,
                AvailableMemory = 8L * 1024 * 1024 * 1024,
                MemoryPercentage = 50.0
            }
        };

        var result = _formatter.FormatSystemMetrics(metrics);

        result.Should().Contain("=== System Resource Usage ===");
        result.Should().Contain("CPU Usage: 45.67%");
        result.Should().Contain("Memory Usage: 50.00%");
        result.Should().Contain("8.00 GB");
        result.Should().Contain("16.00 GB");
    }

    [Fact]
    public void FormatSystemMetrics_ContainsAllRequiredFields()
    {
        var metrics = new SystemMetrics
        {
            CpuUsage = 30.5,
            Memory = new MemoryInfo
            {
                TotalMemory = 8L * 1024 * 1024 * 1024,
                UsedMemory = 4L * 1024 * 1024 * 1024,
                AvailableMemory = 4L * 1024 * 1024 * 1024,
                MemoryPercentage = 50.0
            }
        };

        var result = _formatter.FormatSystemMetrics(metrics);

        result.Should().Contain("CPU Usage:");
        result.Should().Contain("Memory Used:");
        result.Should().Contain("Memory Usage:");
        result.Should().Contain("Available Memory:");
    }

    [Fact]
    public void FormatSystemMetrics_FormatsPercentagesWithTwoDecimals()
    {
        var metrics = new SystemMetrics
        {
            CpuUsage = 33.333333,
            Memory = new MemoryInfo
            {
                TotalMemory = 1000,
                UsedMemory = 333,
                AvailableMemory = 667,
                MemoryPercentage = 33.333333
            }
        };

        var result = _formatter.FormatSystemMetrics(metrics);

        result.Should().Contain("33.33%");
    }

    [Fact]
    public void FormatSystemMetrics_WithZeroValues_DoesNotThrow()
    {
        var metrics = new SystemMetrics
        {
            CpuUsage = 0,
            Memory = new MemoryInfo
            {
                TotalMemory = 0,
                UsedMemory = 0,
                AvailableMemory = 0,
                MemoryPercentage = 0
            }
        };

        var act = () => _formatter.FormatSystemMetrics(metrics);

        act.Should().NotThrow();
    }
}
