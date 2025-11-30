using CPUMetrics.Models;
using System.Text;

namespace CPUMetrics.Services;

public class MetricsFormatter : IMetricsFormatter
{
    private static readonly string[] ByteSizes = { "B", "KB", "MB", "GB", "TB" };
    private const int BytesPerKilobyte = 1024;

    public string FormatBytes(long bytes)
    {
        if (bytes < 0)
            throw new ArgumentOutOfRangeException(nameof(bytes), "Bytes must be non-negative");

        double size = bytes;
        int order = 0;

        while (size >= BytesPerKilobyte && order < ByteSizes.Length - 1)
        {
            order++;
            size /= BytesPerKilobyte;
        }

        return $"{size:F2} {ByteSizes[order]}";
    }

    public string FormatSystemMetrics(SystemMetrics metrics)
    {
        if (metrics == null)
            throw new ArgumentNullException(nameof(metrics));

        if (metrics.Memory == null)
            throw new ArgumentException("Memory information is required", nameof(metrics));

        var sb = new StringBuilder();
        sb.AppendLine("=== System Resource Usage ===");
        sb.AppendLine($"CPU Usage: {metrics.CpuUsage:F2}%");
        sb.AppendLine($"Memory Used: {FormatBytes(metrics.Memory.UsedMemory)} / {FormatBytes(metrics.Memory.TotalMemory)}");
        sb.AppendLine($"Memory Usage: {metrics.Memory.MemoryPercentage:F2}%");
        sb.Append($"Available Memory: {FormatBytes(metrics.Memory.AvailableMemory)}");

        return sb.ToString();
    }
}
