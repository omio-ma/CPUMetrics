namespace CPUMetrics.Services;

public interface IPerformanceCounterWrapper : IDisposable
{
    float NextValue();
}
