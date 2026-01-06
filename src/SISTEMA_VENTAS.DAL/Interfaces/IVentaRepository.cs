using SISTEMA_VENTAS.DOMAIN.Entities;

namespace SISTEMA_VENTAS.DAL.Interfaces;

public interface IVentaRepository : IGenericRepository<Venta>
{
    Task<Venta> RegisterAsync(Venta entity);
    Task<List<DetalleVenta>> ReportAsync(DateTime StartDate, DateTime EndDate);
}
