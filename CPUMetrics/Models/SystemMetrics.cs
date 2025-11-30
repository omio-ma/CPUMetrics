namespace CPUMetrics.Models;

public record SystemMetrics
{
    public double CpuUsage { get; init; }
    public MemoryInfo Memory { get; init; } = null!;
}
