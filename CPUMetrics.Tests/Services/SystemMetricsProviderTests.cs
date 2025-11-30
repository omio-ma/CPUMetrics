using CPUMetrics.Models;
using CPUMetrics.Services;
using FluentAssertions;
using Moq;

namespace CPUMetrics.Tests.Services;

public class SystemMetricsProviderTests
{
    private readonly Mock<IPerformanceCounterFactory> _mockCounterFactory;
    private readonly Mock<IPerformanceCounterWrapper> _mockCpuCounter;
    private readonly Mock<IPerformanceCounterWrapper> _mockMemoryCounter;

    public SystemMetricsProviderTests()
    {
        _mockCounterFactory = new Mock<IPerformanceCounterFactory>();
        _mockCpuCounter = new Mock<IPerformanceCounterWrapper>();
        _mockMemoryCounter = new Mock<IPerformanceCounterWrapper>();
    }

    [Fact]
    public void Constructor_WithNullFactory_ThrowsArgumentNullException()
    {
        var act = () => new SystemMetricsProvider(null!);

        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("counterFactory");
    }

    [Fact]
    public void Constructor_WithNegativeDelay_ThrowsArgumentOutOfRangeException()
    {
        var act = () => new SystemMetricsProvider(_mockCounterFactory.Object, -1);

        act.Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("cpuSampleDelayMs");
    }

    [Fact]
    public void GetCpuUsage_ReturnsCorrectValue()
    {
        _mockCounterFactory
            .Setup(f => f.CreateCounter("Processor", "% Processor Time", "_Total"))
            .Returns(_mockCpuCounter.Object);

        _mockCpuCounter.SetupSequence(c => c.NextValue())
            .Returns(0f)
            .Returns(45.5f);

        var provider = new SystemMetricsProvider(_mockCounterFactory.Object, 0);

        var result = provider.GetCpuUsage();

        result.Should().Be(45.5);
        _mockCpuCounter.Verify(c => c.NextValue(), Times.Exactly(2));
        _mockCpuCounter.Verify(c => c.Dispose(), Times.Once);
    }

    [Fact]
    public void GetCpuUsage_WhenCounterFails_ThrowsInvalidOperationException()
    {
        _mockCounterFactory
            .Setup(f => f.CreateCounter("Processor", "% Processor Time", "_Total"))
            .Throws(new UnauthorizedAccessException("Access denied"));

        var provider = new SystemMetricsProvider(_mockCounterFactory.Object, 0);

        var act = () => provider.GetCpuUsage();

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Failed to read CPU usage: Access denied")
            .WithInnerException<UnauthorizedAccessException>();
    }

    [Fact]
    public void GetMemoryUsage_WithPerformanceCounter_ReturnsCorrectInfo()
    {
        _mockCounterFactory
            .Setup(f => f.CreateCounter("Memory", "Available Bytes", string.Empty))
            .Returns(_mockMemoryCounter.Object);

        var availableMemory = 8L * 1024 * 1024 * 1024;
        _mockMemoryCounter.Setup(c => c.NextValue()).Returns(availableMemory);

        var provider = new SystemMetricsProvider(_mockCounterFactory.Object, 0);

        var result = provider.GetMemoryUsage();

        result.Should().NotBeNull();
        result.AvailableMemory.Should().Be(availableMemory);
        result.TotalMemory.Should().BeGreaterThan(0);
        result.UsedMemory.Should().BeGreaterThanOrEqualTo(0);
        result.MemoryPercentage.Should().BeInRange(0, 100);
        _mockMemoryCounter.Verify(c => c.Dispose(), Times.Once);
    }

    [Fact]
    public void GetMemoryUsage_WhenPerformanceCounterFails_ReturnsFallbackInfo()
    {
        _mockCounterFactory
            .Setup(f => f.CreateCounter("Memory", "Available Bytes", string.Empty))
            .Throws(new UnauthorizedAccessException());

        var provider = new SystemMetricsProvider(_mockCounterFactory.Object, 0);

        var result = provider.GetMemoryUsage();

        result.Should().NotBeNull();
        result.TotalMemory.Should().BeGreaterThan(0);
        result.UsedMemory.Should().BeGreaterThanOrEqualTo(0);
        result.AvailableMemory.Should().BeGreaterThanOrEqualTo(0);
        result.MemoryPercentage.Should().BeInRange(0, 100);
    }

    [Fact]
    public void GetMemoryUsage_MemoryPercentageCalculation_IsCorrect()
    {
        _mockCounterFactory
            .Setup(f => f.CreateCounter("Memory", "Available Bytes", string.Empty))
            .Returns(_mockMemoryCounter.Object);

        _mockMemoryCounter.Setup(c => c.NextValue()).Returns(2L * 1024 * 1024 * 1024);

        var provider = new SystemMetricsProvider(_mockCounterFactory.Object, 0);
        var result = provider.GetMemoryUsage();

        var expectedPercentage = (double)result.UsedMemory / result.TotalMemory * 100;
        result.MemoryPercentage.Should().BeApproximately(expectedPercentage, 0.01);
    }

    [Fact]
    public void GetSystemMetrics_ReturnsCombinedMetrics()
    {
        _mockCounterFactory
            .Setup(f => f.CreateCounter("Processor", "% Processor Time", "_Total"))
            .Returns(_mockCpuCounter.Object);

        _mockCounterFactory
            .Setup(f => f.CreateCounter("Memory", "Available Bytes", string.Empty))
            .Returns(_mockMemoryCounter.Object);

        _mockCpuCounter.SetupSequence(c => c.NextValue())
            .Returns(0f)
            .Returns(55.5f);

        _mockMemoryCounter.Setup(c => c.NextValue()).Returns(4L * 1024 * 1024 * 1024);

        var provider = new SystemMetricsProvider(_mockCounterFactory.Object, 0);

        var result = provider.GetSystemMetrics();

        result.Should().NotBeNull();
        result.CpuUsage.Should().Be(55.5);
        result.Memory.Should().NotBeNull();
        result.Memory.AvailableMemory.Should().Be(4L * 1024 * 1024 * 1024);
    }
}
