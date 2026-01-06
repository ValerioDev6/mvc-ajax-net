using SISTEMA_VENTAS.DAL.DBContext;
using SISTEMA_VENTAS.DAL.Interfaces;
using SISTEMA_VENTAS.DOMAIN.Entities;

namespace SISTEMA_VENTAS.DAL.Implementation;

public class DetalleVentaRepository : GenericRepository<DetalleVenta>, IDetalleVentaRepository
{
    private readonly DbSystemSalesBasicContext _context;

    public DetalleVentaRepository(DbSystemSalesBasicContext context)
        : base(context)
    {
        _context = context;
    }
}
