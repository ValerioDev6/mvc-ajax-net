using Microsoft.EntityFrameworkCore;
using SISTEMA_VENTAS.DAL.DBContext;
using SISTEMA_VENTAS.DAL.Interfaces;
using SISTEMA_VENTAS.DOMAIN.Entities;

namespace SISTEMA_VENTAS.DAL.Implementation;

public class VentaRepository : GenericRepository<Venta>, IVentaRepository
{
    private readonly DbSystemSalesBasicContext _context;

    public VentaRepository(DbSystemSalesBasicContext context)
        : base(context)
    {
        _context = context;
    }

    public async Task<Venta> RegisterAsync(Venta entity)
    {
        var newSale = new Venta();
        using (var transaction = _context.Database.BeginTransaction())
        {
            try
            {
                foreach (var dv in entity.DetalleVenta)
                {
                    var product = _context
                        .Productos.Where(p => p.IdCategoria == dv.IdProducto)
                        .First();
                    product.Stock = product.Stock - dv.Cantidad;
                    _context.Productos.Update(product);
                }
                await _context.SaveChangesAsync();

                var number_correlative = _context
                    .NumeroCorrelativos.Where(n => n.Gestion == "Ventas")
                    .First();

                number_correlative.UltimoNumero = number_correlative.UltimoNumero + 1;
                number_correlative.FechaActualizacion = DateTime.Now;

                _context.NumeroCorrelativos.Update(number_correlative);
                await _context.SaveChangesAsync();

                string ceros = string.Concat(
                    Enumerable.Repeat("0", number_correlative.CantidadDigitos)
                );

                string number_sale = ceros + number_correlative.UltimoNumero.ToString();
                number_sale = number_sale.Substring(
                    number_sale.Length - number_correlative.CantidadDigitos,
                    number_correlative.CantidadDigitos
                );

                entity.NumeroVenta = number_sale;

                await _context.Venta.AddAsync(entity);
                await _context.SaveChangesAsync();

                newSale = entity;
                transaction.Commit();
            }
            catch (Exception)
            {
                transaction.Rollback();
                throw;
            }
        }

        return newSale;
    }

    public async Task<List<DetalleVenta>> ReportAsync(DateTime StartDate, DateTime EndDate)
    {
        List<DetalleVenta> ListResumen = await _context
            .DetalleVenta.Include(y => y.IdVentaNavigation)
                .ThenInclude(u => u.IdUsuarioNavigation)
            .Include(v => v.IdVentaNavigation)
                .ThenInclude(tdv => tdv.IdTipoDocumentoVentaNavigation)
            .Where(dv =>
                dv.IdVentaNavigation.FechaRegistro.Date >= StartDate.Date
                && dv.IdVentaNavigation.FechaRegistro.Date <= EndDate
            )
            .ToListAsync();

        return ListResumen!;
    }
}
