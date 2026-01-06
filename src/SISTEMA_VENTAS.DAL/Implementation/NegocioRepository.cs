using SISTEMA_VENTAS.DAL.DBContext;
using SISTEMA_VENTAS.DAL.Interfaces;
using SISTEMA_VENTAS.DOMAIN.Entities;

namespace SISTEMA_VENTAS.DAL.Implementation;

public class NegocioRepository : GenericRepository<Negocio>, INegocioRepository
{
    private readonly DbSystemSalesBasicContext _context;

    public NegocioRepository(DbSystemSalesBasicContext context)
        : base(context)
    {
        _context = context;
    }
}
