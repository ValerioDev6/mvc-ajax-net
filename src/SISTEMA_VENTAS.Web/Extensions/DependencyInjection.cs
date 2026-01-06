using System.Reflection;
using Mapster;
using MapsterMapper;

namespace SISTEMA_VENTAS.Web.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddMapsterConfiguration(this IServiceCollection services)
    {
        var config = TypeAdapterConfig.GlobalSettings;

        config.Scan(Assembly.GetExecutingAssembly());
        services.AddSingleton(config);
        services.AddScoped<IMapper, ServiceMapper>();

        return services;
    }
}
