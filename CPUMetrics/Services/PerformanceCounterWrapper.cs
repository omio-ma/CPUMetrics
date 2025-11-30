using System.Diagnostics;

namespace CPUMetrics.Services;

public class PerformanceCounterWrapper : IPerformanceCounterWrapper
{
    private readonly PerformanceCounter _counter;
    private bool _disposed;

    public PerformanceCounterWrapper(string categoryName, string counterName, string instanceName)
    {
        _counter = new PerformanceCounter(categoryName, counterName, instanceName);
    }

    public float NextValue()
    {
        return _counter.NextValue();
    }

    public void Dispose()
    {
        if (_disposed) return;

        _counter?.Dispose();
        _disposed = true;
    }
}
