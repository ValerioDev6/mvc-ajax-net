using SISTEMA_VENTAS.DAL.DBContext;
using SISTEMA_VENTAS.DAL.Interfaces;
using SISTEMA_VENTAS.DOMAIN.Entities;

namespace SISTEMA_VENTAS.DAL.Implementation;

public class UsuarioRepository : GenericRepository<Usuario>, IUsuarioRepository
{
    private readonly DbSystemSalesBasicContext _context;

    public UsuarioRepository(DbSystemSalesBasicContext context)
        : base(context)
    {
        _context = context;
    }
}
