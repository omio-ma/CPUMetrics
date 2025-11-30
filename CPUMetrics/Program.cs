using CPUMetrics.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CPUMetrics;

class Program
{
    static int Main(string[] args)
    {
        var serviceProvider = ConfigureServices();

        try
        {
            var metricsProvider = serviceProvider.GetRequiredService<ISystemMetricsProvider>();
            var formatter = serviceProvider.GetRequiredService<IMetricsFormatter>();

            var metrics = metricsProvider.GetSystemMetrics();
            var output = formatter.FormatSystemMetrics(metrics);

            Console.WriteLine(output);

            return 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            return 1;
        }
        finally
        {
            if (serviceProvider is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }
    }

    private static ServiceProvider ConfigureServices()
    {
        var services = new ServiceCollection();

        services.AddSingleton<IPerformanceCounterFactory, PerformanceCounterFactory>();
        services.AddSingleton<ISystemMetricsProvider, SystemMetricsProvider>();
        services.AddSingleton<IMetricsFormatter, MetricsFormatter>();

        return services.BuildServiceProvider();
    }
}
