namespace CPUMetrics.Services;

public class PerformanceCounterFactory : IPerformanceCounterFactory
{
    public IPerformanceCounterWrapper CreateCounter(string categoryName, string counterName, string instanceName)
    {
        return new PerformanceCounterWrapper(categoryName, counterName, instanceName);
    }
}
