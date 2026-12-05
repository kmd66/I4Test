using I4Terst.Core.Domain.Models;
using System.Reflection;
using System.Text.Json;
namespace I4Terst.Api.Helper;

public static class DependencyInjection
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        Rule(services);

        return services;
    }

    private static void Rule(IServiceCollection services)
    {
        var path = Path.Combine(
            AppContext.BaseDirectory,
            "rules.json"
        );
        var json = File.ReadAllText(path);
        services.AddSingleton(new RuleService(json));

    }

    private static void InfrastructureDependency(IServiceCollection services)
    {
    }

    private static void servicesScanWithName(IServiceCollection services, Assembly ass)
    {
    }
}
