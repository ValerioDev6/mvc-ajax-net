using System.Globalization;
using Microsoft.EntityFrameworkCore;
using SISTEMA_VENTAS.BLL.Interfaces;
using SISTEMA_VENTAS.DAL.Interfaces;
using SISTEMA_VENTAS.DOMAIN.Entities;

namespace SISTEMA_VENTAS.BLL.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWork _unitOfWork;
        private DateTime FechaInicio = DateTime.Now;

        public DashboardService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            FechaInicio = FechaInicio.AddDays(-7);
        }

        public async Task<int> TotalVentasUltimSemna()
        {
            try
            {
                var query = await _unitOfWork.Venta.ConsultAsync(v =>
                    v.FechaRegistro.Date >= FechaInicio.Date
                );
                int total = query.Count();

                return total;
            }
            catch
            {
                throw;
            }
        }

        public async Task<Dictionary<string, int>> ProductosTopUtlimaSemana()
        {
            try
            {
                var query = await _unitOfWork.DetalleVenta.ConsultAsync();

                Dictionary<string, int> resultado = query
                    .Include(v => v.IdVentaNavigation)
                    .Where(dv => dv.IdVentaNavigation.FechaRegistro.Date >= FechaInicio.Date)
                    .GroupBy(dv => dv.DescripcionProducto)
                    .OrderByDescending(g => g.Count())
                    .Select(dv => new { producto = dv.Key, total = dv.Count() })
                    .ToDictionary(keySelector: r => r.producto, elementSelector: r => r.total);

                return resultado;
            }
            catch
            {
                throw;
            }
        }

        public async Task<int> TotalCategorias()
        {
            try
            {
                var query = await _unitOfWork.Categoria.ConsultAsync();
                int total = query.Count();

                return total;
            }
            catch
            {
                throw;
            }
        }

        public async Task<string> TotalIngresosUltimaSemaana()
        {
            try
            {
                var query = await _unitOfWork.Venta.ConsultAsync(v =>
                    v.FechaRegistro.Date >= FechaInicio.Date
                );

                decimal resultado = query.Select(v => v.Total).Sum(v => v);

                return Convert.ToString(resultado, new CultureInfo("es-PE"));
            }
            catch
            {
                throw;
            }
        }

        public async Task<int> TotalProductos()
        {
            try
            {
                var query = await _unitOfWork.Product.ConsultAsync();
                int total = query.Count();

                return total;
            }
            catch
            {
                throw;
            }
        }

        public async Task<Dictionary<string, int>> VentasUltimaSemana()
        {
            try
            {
                var query = await _unitOfWork.Venta.ConsultAsync(v =>
                    v.FechaRegistro.Date >= FechaInicio.Date
                );

                Dictionary<string, int> resultado = query
                    .GroupBy(v => v.FechaRegistro.Date)
                    .OrderByDescending(g => g.Key)
                    .Select(dv => new { fecha = dv.Key.ToString("dd/MM/yyyy"), total = dv.Count() })
                    .ToDictionary(keySelector: r => r.fecha, elementSelector: r => r.total);

                return resultado;
            }
            catch
            {
                throw;
            }
        }
    }
}
