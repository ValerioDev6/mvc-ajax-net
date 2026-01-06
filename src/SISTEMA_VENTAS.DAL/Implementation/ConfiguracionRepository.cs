using SISTEMA_VENTAS.DAL.DBContext;
using SISTEMA_VENTAS.DAL.Interfaces;
using SISTEMA_VENTAS.DOMAIN.Entities;

namespace SISTEMA_VENTAS.DAL.Implementation;

public class ConfiguracionRepository : GenericRepository<Configuracion>, IConfiguracionRepository
{
    private readonly DbSystemSalesBasicContext _context;

    public ConfiguracionRepository(DbSystemSalesBasicContext context)
        : base(context)
    {
        _context = context;
    }
}
