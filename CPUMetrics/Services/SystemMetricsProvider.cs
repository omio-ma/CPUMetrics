using CPUMetrics.Models;

namespace CPUMetrics.Services;

public class SystemMetricsProvider : ISystemMetricsProvider
{
    private readonly IPerformanceCounterFactory _counterFactory;
    private readonly int _cpuSampleDelayMs;

    public SystemMetricsProvider(IPerformanceCounterFactory counterFactory, int cpuSampleDelayMs = 500)
    {
        _counterFactory = counterFactory ?? throw new ArgumentNullException(nameof(counterFactory));

        if (cpuSampleDelayMs < 0)
            throw new ArgumentOutOfRangeException(nameof(cpuSampleDelayMs), "CPU sample delay must be non-negative");

        _cpuSampleDelayMs = cpuSampleDelayMs;
    }

    public double GetCpuUsage()
    {
        try
        {
            using var cpuCounter = _counterFactory.CreateCounter("Processor", "% Processor Time", "_Total");

            cpuCounter.NextValue();
            Thread.Sleep(_cpuSampleDelayMs);
            return cpuCounter.NextValue();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to read CPU usage: {ex.Message}", ex);
        }
    }

    public MemoryInfo GetMemoryUsage()
    {
        var gcMemoryInfo = GC.GetGCMemoryInfo();
        long totalMemory = (long)gcMemoryInfo.TotalAvailableMemoryBytes;

        try
        {
            using var availableMemCounter = _counterFactory.CreateCounter("Memory", "Available Bytes", string.Empty);
            long availableMemory = (long)availableMemCounter.NextValue();

            long totalPhysicalMemory = totalMemory;
            long usedPhysicalMemory = totalPhysicalMemory - availableMemory;

            return new MemoryInfo
            {
                TotalMemory = totalPhysicalMemory,
                UsedMemory = usedPhysicalMemory,
                AvailableMemory = availableMemory,
                MemoryPercentage = totalPhysicalMemory > 0
                    ? (double)usedPhysicalMemory / totalPhysicalMemory * 100
                    : 0
            };
        }
        catch
        {
            long usedMemory = GC.GetTotalMemory(false);
            long availableMemory = totalMemory - usedMemory;

            return new MemoryInfo
            {
                TotalMemory = totalMemory,
                UsedMemory = usedMemory,
                AvailableMemory = availableMemory,
                MemoryPercentage = totalMemory > 0
                    ? (double)usedMemory / totalMemory * 100
                    : 0
            };
        }
    }

    public SystemMetrics GetSystemMetrics()
    {
        return new SystemMetrics
        {
            CpuUsage = GetCpuUsage(),
            Memory = GetMemoryUsage()
        };
    }
}
