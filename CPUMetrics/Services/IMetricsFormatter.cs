using CPUMetrics.Models;

namespace CPUMetrics.Services;

public interface IMetricsFormatter
{
    string FormatBytes(long bytes);
    string FormatSystemMetrics(SystemMetrics metrics);
}
