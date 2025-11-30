namespace CPUMetrics.Models;

public record MemoryInfo
{
    public long TotalMemory { get; init; }
    public long UsedMemory { get; init; }
    public long AvailableMemory { get; init; }
    public double MemoryPercentage { get; init; }
}
