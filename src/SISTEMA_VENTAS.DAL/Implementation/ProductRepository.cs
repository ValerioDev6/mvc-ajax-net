using SISTEMA_VENTAS.DAL.DBContext;
using SISTEMA_VENTAS.DAL.Interfaces;
using SISTEMA_VENTAS.DOMAIN.Entities;

namespace SISTEMA_VENTAS.DAL.Implementation;

public class ProductRepository : GenericRepository<Producto>, IProductRepository
{
    private readonly DbSystemSalesBasicContext _context;

    public ProductRepository(DbSystemSalesBasicContext context)
        : base(context)
    {
        _context = context;
    }
}
