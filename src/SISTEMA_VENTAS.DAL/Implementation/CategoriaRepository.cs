using SISTEMA_VENTAS.DAL.DBContext;
using SISTEMA_VENTAS.DAL.Interfaces;
using SISTEMA_VENTAS.DOMAIN.Entities;

namespace SISTEMA_VENTAS.DAL.Implementation;

public class CategoriaRepository : GenericRepository<Categoria>, ICategoriaRepository
{
    private readonly DbSystemSalesBasicContext _context;

    public CategoriaRepository(DbSystemSalesBasicContext context)
        : base(context)
    {
        _context = context;
    }
}
