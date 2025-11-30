using CPUMetrics.Models;
using CPUMetrics.Services;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace CPUMetrics.Tests.Integration;

public class EndToEndTests
{
    [Fact]
    public void CompleteWorkflow_WithMockedCounters_ProducesExpectedOutput()
    {
        var mockFactory = new Mock<IPerformanceCounterFactory>();
        var mockCpuCounter = new Mock<IPerformanceCounterWrapper>();
        var mockMemoryCounter = new Mock<IPerformanceCounterWrapper>();

        mockFactory
            .Setup(f => f.CreateCounter("Processor", "% Processor Time", "_Total"))
            .Returns(mockCpuCounter.Object);

        mockFactory
            .Setup(f => f.CreateCounter("Memory", "Available Bytes", string.Empty))
            .Returns(mockMemoryCounter.Object);

        mockCpuCounter.SetupSequence(c => c.NextValue())
            .Returns(0f)
            .Returns(65.5f);

        mockMemoryCounter.Setup(c => c.NextValue())
            .Returns(4L * 1024 * 1024 * 1024);

        var services = new ServiceCollection();
        services.AddSingleton<IPerformanceCounterFactory>(mockFactory.Object);
        services.AddSingleton<ISystemMetricsProvider>(sp =>
            new SystemMetricsProvider(sp.GetRequiredService<IPerformanceCounterFactory>(), 0));
        services.AddSingleton<IMetricsFormatter, MetricsFormatter>();

        var serviceProvider = services.BuildServiceProvider();

        var metricsProvider = serviceProvider.GetRequiredService<ISystemMetricsProvider>();
        var formatter = serviceProvider.GetRequiredService<IMetricsFormatter>();

        var metrics = metricsProvider.GetSystemMetrics();
        var output = formatter.FormatSystemMetrics(metrics);

        metrics.Should().NotBeNull();
        metrics.CpuUsage.Should().Be(65.5);
        metrics.Memory.Should().NotBeNull();

        output.Should().Contain("=== System Resource Usage ===");
        output.Should().Contain("CPU Usage: 65.50%");
        output.Should().Contain("4.00 GB");

        mockCpuCounter.Verify(c => c.Dispose(), Times.Once);
        mockMemoryCounter.Verify(c => c.Dispose(), Times.Once);
    }

    [Fact]
    public void CompleteWorkflow_WhenCpuCounterFails_ThrowsException()
    {
        var mockFactory = new Mock<IPerformanceCounterFactory>();

        mockFactory
            .Setup(f => f.CreateCounter("Processor", "% Processor Time", "_Total"))
            .Throws(new UnauthorizedAccessException("No access"));

        var services = new ServiceCollection();
        services.AddSingleton<IPerformanceCounterFactory>(mockFactory.Object);
        services.AddSingleton<ISystemMetricsProvider>(sp =>
            new SystemMetricsProvider(sp.GetRequiredService<IPerformanceCounterFactory>(), 0));
        services.AddSingleton<IMetricsFormatter, MetricsFormatter>();

        var serviceProvider = services.BuildServiceProvider();

        var metricsProvider = serviceProvider.GetRequiredService<ISystemMetricsProvider>();

        var act = () => metricsProvider.GetSystemMetrics();

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Failed to read CPU usage*");
    }

    [Fact]
    public void CompleteWorkflow_WithFallbackMemory_StillProducesOutput()
    {
        var mockFactory = new Mock<IPerformanceCounterFactory>();
        var mockCpuCounter = new Mock<IPerformanceCounterWrapper>();

        mockFactory
            .Setup(f => f.CreateCounter("Processor", "% Processor Time", "_Total"))
            .Returns(mockCpuCounter.Object);

        mockFactory
            .Setup(f => f.CreateCounter("Memory", "Available Bytes", string.Empty))
            .Throws(new UnauthorizedAccessException());

        mockCpuCounter.SetupSequence(c => c.NextValue())
            .Returns(0f)
            .Returns(42.0f);

        var services = new ServiceCollection();
        services.AddSingleton<IPerformanceCounterFactory>(mockFactory.Object);
        services.AddSingleton<ISystemMetricsProvider>(sp =>
            new SystemMetricsProvider(sp.GetRequiredService<IPerformanceCounterFactory>(), 0));
        services.AddSingleton<IMetricsFormatter, MetricsFormatter>();

        var serviceProvider = services.BuildServiceProvider();

        var metricsProvider = serviceProvider.GetRequiredService<ISystemMetricsProvider>();
        var formatter = serviceProvider.GetRequiredService<IMetricsFormatter>();

        var metrics = metricsProvider.GetSystemMetrics();
        var output = formatter.FormatSystemMetrics(metrics);

        metrics.Should().NotBeNull();
        metrics.CpuUsage.Should().Be(42.0);
        metrics.Memory.Should().NotBeNull();
        metrics.Memory.TotalMemory.Should().BeGreaterThan(0);

        output.Should().Contain("CPU Usage: 42.00%");
    }

    [Fact]
    public void DependencyInjection_ResolvesAllDependencies()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IPerformanceCounterFactory, PerformanceCounterFactory>();
        services.AddSingleton<ISystemMetricsProvider, SystemMetricsProvider>();
        services.AddSingleton<IMetricsFormatter, MetricsFormatter>();

        var serviceProvider = services.BuildServiceProvider();

        var factory = serviceProvider.GetService<IPerformanceCounterFactory>();
        var metricsProvider = serviceProvider.GetService<ISystemMetricsProvider>();
        var formatter = serviceProvider.GetService<IMetricsFormatter>();

        factory.Should().NotBeNull().And.BeOfType<PerformanceCounterFactory>();
        metricsProvider.Should().NotBeNull().And.BeOfType<SystemMetricsProvider>();
        formatter.Should().NotBeNull().And.BeOfType<MetricsFormatter>();
    }

    [Fact]
    public void PerformanceCounterWrapper_DisposesCorrectly()
    {
        var mockFactory = new Mock<IPerformanceCounterFactory>();
        var mockCounter = new Mock<IPerformanceCounterWrapper>();

        mockFactory
            .Setup(f => f.CreateCounter(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
            .Returns(mockCounter.Object);

        var provider = new SystemMetricsProvider(mockFactory.Object, 0);

        try
        {
            provider.GetCpuUsage();
        }
        catch
        {
        }

        mockCounter.Verify(c => c.Dispose(), Times.Once);
    }

    [Fact]
    public void SystemMetrics_AllPropertiesArePopulated()
    {
        var mockFactory = new Mock<IPerformanceCounterFactory>();
        var mockCpuCounter = new Mock<IPerformanceCounterWrapper>();
        var mockMemoryCounter = new Mock<IPerformanceCounterWrapper>();

        mockFactory
            .Setup(f => f.CreateCounter("Processor", "% Processor Time", "_Total"))
            .Returns(mockCpuCounter.Object);

        mockFactory
            .Setup(f => f.CreateCounter("Memory", "Available Bytes", string.Empty))
            .Returns(mockMemoryCounter.Object);

        mockCpuCounter.SetupSequence(c => c.NextValue())
            .Returns(0f)
            .Returns(75.0f);

        mockMemoryCounter.Setup(c => c.NextValue())
            .Returns(2L * 1024 * 1024 * 1024);

        var provider = new SystemMetricsProvider(mockFactory.Object, 0);

        var metrics = provider.GetSystemMetrics();

        metrics.CpuUsage.Should().BeGreaterThanOrEqualTo(0);
        metrics.Memory.TotalMemory.Should().BeGreaterThan(0);
        metrics.Memory.UsedMemory.Should().BeGreaterThanOrEqualTo(0);
        metrics.Memory.AvailableMemory.Should().BeGreaterThanOrEqualTo(0);
        metrics.Memory.MemoryPercentage.Should().BeInRange(0, 100);
    }
}
