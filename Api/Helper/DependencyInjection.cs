using I4Test.Core.Application.Helper;
using I4Test.Core.Domain;
using I4Test.Core.Domain.Models;
using I4Test.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace I4Test.Api.Helper;

public static class DependencyInjection
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        AppSetings.SetProperty(AppContext.BaseDirectory);
        InfrastructureDependency(services);
        AddRule(services);
        
        services.AddScoped<SensorList>();
        services.AddSingleton<ReadingsProcessingLock>();

        services.AddMediatR(cfg =>cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

        //servicesScanWithName(services, Assembly.Load(""));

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
        services.AddDbContextPool<AppContexts>(options =>
        {
            //sql.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
            options.UseSqlServer(AppSetings.WriteConnection);
            options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
        });

        services.AddScoped<ISensorRecordRead, SensorRecordRead>();
        services.AddScoped<ISensorRecordWrite, SensorRecordWrite>();
    }

    private static void servicesScanWithName(IServiceCollection services, Assembly ass)
    {
    }
}
