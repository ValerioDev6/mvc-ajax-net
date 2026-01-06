using SISTEMA_VENTAS.DAL.DBContext;
using SISTEMA_VENTAS.DAL.Interfaces;
using SISTEMA_VENTAS.DOMAIN.Entities;

namespace SISTEMA_VENTAS.DAL.Implementation;

public class TipoDocumentoVentaRepository
    : GenericRepository<TipoDocumentoVenta>,
        ITipoDocumentoVentaRepository
{
    private readonly DbSystemSalesBasicContext _context;

    public TipoDocumentoVentaRepository(DbSystemSalesBasicContext context)
        : base(context)
    {
        _context = context;
    }
}
