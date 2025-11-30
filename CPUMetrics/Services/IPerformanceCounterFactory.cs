namespace CPUMetrics.Services;

public interface IPerformanceCounterFactory
{
    IPerformanceCounterWrapper CreateCounter(string categoryName, string counterName, string instanceName);
}
