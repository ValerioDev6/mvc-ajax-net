using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SISTEMA_VENTAS.DAL.DBContext;
using SISTEMA_VENTAS.DAL.Implementation;
using SISTEMA_VENTAS.DAL.Interfaces;

namespace SISTEMA_VENTAS.DAL.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddDataAccessLayer(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddDbContext<DbSystemSalesBasicContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("SistemaVentasDB"));
        });

        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddTransient<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ICategoriaRepository, CategoriaRepository>();
        services.AddScoped<IConfiguracionRepository, ConfiguracionRepository>();
        services.AddScoped<IDetalleVentaRepository, DetalleVentaRepository>();
        services.AddScoped<IMenuRepository, MenuRepository>();
        services.AddScoped<INegocioRepository, NegocioRepository>();
        services.AddScoped<INumeroCorrelativoRepository, NumeroCorrelativoRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IRolMenuRepository, RolMenuRepository>();
        services.AddScoped<IRolRepository, RolRepository>();
        services.AddScoped<ITipoDocumentoVentaRepository, TipoDocumentoVentaRepository>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IVentaRepository, VentaRepository>();

        return services;
    }
}
