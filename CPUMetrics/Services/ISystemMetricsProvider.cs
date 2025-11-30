using CPUMetrics.Models;

namespace CPUMetrics.Services;

public interface ISystemMetricsProvider
{
    double GetCpuUsage();
    MemoryInfo GetMemoryUsage();
    SystemMetrics GetSystemMetrics();
}
