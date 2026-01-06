using SISTEMA_VENTAS.DAL.DBContext;
using SISTEMA_VENTAS.DAL.Interfaces;
using SISTEMA_VENTAS.DOMAIN.Entities;

namespace SISTEMA_VENTAS.DAL.Implementation;

public class RolMenuRepository : GenericRepository<RolMenu>, IRolMenuRepository
{
    private readonly DbSystemSalesBasicContext _context;

    public RolMenuRepository(DbSystemSalesBasicContext context)
        : base(context)
    {
        _context = context;
    }
}
