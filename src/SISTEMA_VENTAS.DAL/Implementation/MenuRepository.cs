using SISTEMA_VENTAS.DAL.DBContext;
using SISTEMA_VENTAS.DAL.Interfaces;
using SISTEMA_VENTAS.DOMAIN.Entities;

namespace SISTEMA_VENTAS.DAL.Implementation;

public class MenuRepository : GenericRepository<Menu>, IMenuRepository
{
    private readonly DbSystemSalesBasicContext _context;

    public MenuRepository(DbSystemSalesBasicContext context)
        : base(context)
    {
        _context = context;
    }
}
