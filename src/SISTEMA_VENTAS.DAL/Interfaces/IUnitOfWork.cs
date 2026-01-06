using System.Transactions;

namespace SISTEMA_VENTAS.DAL.Interfaces;

public interface IUnitOfWork : IDisposable
{
    ICategoriaRepository Categoria { get; }
    IConfiguracionRepository Configuracion { get; }
    IDetalleVentaRepository DetalleVenta { get; }
    IMenuRepository Menu { get; }
    INegocioRepository Negocio { get; }
    INumeroCorrelativoRepository NumeroCorrelativo { get; }
    IProductRepository Product { get; }
    IRolMenuRepository RolMenu { get; }
    IRolRepository Rol { get; }
    ITipoDocumentoVentaRepository TipoDocumentoVenta { get; }
    IUsuarioRepository Usuario { get; }
    IVentaRepository Venta { get; }
    Task<int> SaveChangesAsync();
    TransactionScope BeginTransaction();
}
