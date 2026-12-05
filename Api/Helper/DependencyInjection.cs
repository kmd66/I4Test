using I4Terst.Core.Domain.Models;
using System.Reflection;
using System.Text.Json;
namespace I4Terst.Api.Helper;

public static class DependencyInjection
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        ReadFile(services);

        return services;
    }

    private static void ReadFile(IServiceCollection services)
    {
        var path = Path.Combine(
            AppContext.BaseDirectory,
            "rules.json"
        );
        var json = File.ReadAllText(path);
        services.AddSingleton(new RuleService(json));

        var pathReadings = Path.Combine(
            AppContext.BaseDirectory,
            "readings.jsonl"
        );
        var jsonReadings = File.ReadAllText(pathReadings);
        var sensorList = new SensorList();
        sensorList.SetList(jsonReadings);
        services.AddSingleton(sensorList);
    }

    private static void InfrastructureDependency(IServiceCollection services)
    {
    }

    private static void servicesScanWithName(IServiceCollection services, Assembly ass)
    {
    }
}
