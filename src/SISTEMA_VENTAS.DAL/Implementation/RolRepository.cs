using SISTEMA_VENTAS.DAL.DBContext;
using SISTEMA_VENTAS.DAL.Interfaces;
using SISTEMA_VENTAS.DOMAIN.Entities;

namespace SISTEMA_VENTAS.DAL.Implementation;

public class RolRepository : GenericRepository<Rol>, IRolRepository
{
    private readonly DbSystemSalesBasicContext _context;

    public RolRepository(DbSystemSalesBasicContext context)
        : base(context)
    {
        _context = context;
    }
}
