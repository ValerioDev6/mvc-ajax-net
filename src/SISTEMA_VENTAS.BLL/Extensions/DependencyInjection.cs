using Microsoft.Extensions.DependencyInjection;
using SISTEMA_VENTAS.BLL.Interfaces;
using SISTEMA_VENTAS.BLL.Services;

namespace SISTEMA_VENTAS.BLL.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLogicLayer(this IServiceCollection services)
    {
        services.AddScoped<ICorreoService, CorreoService>();
        services.AddScoped<ICloudinaryService, CloudinaryService>();
        services.AddScoped<IUtilityService, UtilityService>();

        services.AddScoped<IusuarioService, UsuarioService>();
        services.AddScoped<IRolService, RolService>();
        services.AddScoped<INegocioService, NegocioService>();

        services.AddScoped<ICategoriaService, CategoriaService>();
        services.AddScoped<IProductService, ProductService>();

        services.AddScoped<ITipoDocumentoVentaService, TipoDocumentoVentaService>();
        services.AddScoped<IVentaService, VentaService>();

        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IMenuService, MenuService>();

        return services;
    }
}
