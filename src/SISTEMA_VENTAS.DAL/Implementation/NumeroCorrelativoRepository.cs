using SISTEMA_VENTAS.DAL.DBContext;
using SISTEMA_VENTAS.DAL.Interfaces;
using SISTEMA_VENTAS.DOMAIN.Entities;

namespace SISTEMA_VENTAS.DAL.Implementation;

public class NumeroCorrelativoRepository
    : GenericRepository<NumeroCorrelativo>,
        INumeroCorrelativoRepository
{
    private readonly DbSystemSalesBasicContext _context;

    public NumeroCorrelativoRepository(DbSystemSalesBasicContext context)
        : base(context)
    {
        _context = context;
    }
}
