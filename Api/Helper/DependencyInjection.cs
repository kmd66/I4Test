using I4Test.Core.Domain;
using I4Test.Core.Domain.Models;
using System.Reflection;
using System.Text.Json;
namespace I4Test.Api.Helper;

public static class DependencyInjection
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        AppSetings.SetProperty(AppContext.BaseDirectory);
        AddRule(services);
        
        services.AddScoped<SensorList>();
        
        services.AddMediatR(cfg =>cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));


        return services;
    }

    private static void AddRule(IServiceCollection services)
    {
        var path = Path.Combine(
            AppSetings.BaseDirectory,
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
