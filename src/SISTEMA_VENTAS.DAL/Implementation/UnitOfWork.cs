using System.Transactions;
using SISTEMA_VENTAS.DAL.DBContext;
using SISTEMA_VENTAS.DAL.Interfaces;

namespace SISTEMA_VENTAS.DAL.Implementation;

public class UnitOfWork : IUnitOfWork
{
    private readonly DbSystemSalesBasicContext _context;
    public ICategoriaRepository Categoria { get; }
    public IConfiguracionRepository Configuracion { get; }

    public IDetalleVentaRepository DetalleVenta { get; }

    public IMenuRepository Menu { get; }

    public INegocioRepository Negocio { get; }
    public INumeroCorrelativoRepository NumeroCorrelativo { get; }

    public IProductRepository Product { get; }

    public IRolMenuRepository RolMenu { get; }

    public IRolRepository Rol { get; }

    public ITipoDocumentoVentaRepository TipoDocumentoVenta { get; }
    public IUsuarioRepository Usuario { get; }

    public IVentaRepository Venta { get; }

    public UnitOfWork(DbSystemSalesBasicContext context)
    {
        _context = context;
        Categoria = new CategoriaRepository(_context);
        Configuracion = new ConfiguracionRepository(_context);
        DetalleVenta = new DetalleVentaRepository(_context);
        Menu = new MenuRepository(_context);
        Negocio = new NegocioRepository(_context);
        NumeroCorrelativo = new NumeroCorrelativoRepository(_context);
        Product = new ProductRepository(_context);
        RolMenu = new RolMenuRepository(_context);
        Rol = new RolRepository(_context);
        TipoDocumentoVenta = new TipoDocumentoVentaRepository(_context);
        Usuario = new UsuarioRepository(_context);
        Venta = new VentaRepository(_context);
    }

    public TransactionScope BeginTransaction()
    {
        throw new NotImplementedException();
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context?.Dispose();
        GC.SuppressFinalize(this);
    }
}
