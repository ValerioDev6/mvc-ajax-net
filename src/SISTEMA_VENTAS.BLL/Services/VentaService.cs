using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SISTEMA_VENTAS.BLL.Interfaces;
using SISTEMA_VENTAS.DAL.Implementation;
using SISTEMA_VENTAS.DAL.Interfaces;
using SISTEMA_VENTAS.DOMAIN.Entities;

namespace SISTEMA_VENTAS.BLL.Services
{
    public class VentaService : IVentaService
    {
        private readonly IUnitOfWork _unitOfWork;

        public VentaService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<Producto>> ObtenerProduct(string busqueda)
        {
            var query = await _unitOfWork.Product.ConsultAsync(p =>
                p.EsActivo == true
                && p.Stock > 0
                && string.Concat(p.CodigoBarra, p.Marca, p.Descripcion).Contains(busqueda)
            );
            return query.Include(c => c.IdCategoriaNavigation).ToList();
        }

        public async Task<Venta> Registrar(Venta entity)
        {
            try
            {
                return await _unitOfWork.Venta.RegisterAsync(entity);
            }
            catch
            {
                throw;
            }
        }

        public async Task<List<Venta>> Historial(
            string numeroVenta,
            string fechaInicio,
            string fechaFin
        )
        {
            var query = await _unitOfWork.Venta.ConsultAsync();
            fechaInicio = fechaInicio is null ? "" : fechaInicio;
            fechaFin = fechaFin is null ? "" : fechaFin;

            if (fechaInicio != "" && fechaFin != "")
            {
                var fecha_inicio = DateTime.ParseExact(
                    fechaInicio,
                    "dd/MM/yyyy",
                    new CultureInfo("es-PE")
                );
                var fecha_fin = DateTime.ParseExact(
                    fechaFin,
                    "dd/MM/yyyy",
                    new CultureInfo("es-PE")
                );

                return query
                    .Where(v =>
                        v.FechaRegistro.Date >= fecha_inicio.Date
                        && v.FechaRegistro.Date <= fecha_fin.Date
                    )
                    .Include(tdv => tdv.IdTipoDocumentoVentaNavigation)
                    .Include(u => u.IdUsuarioNavigation)
                    .Include(dv => dv.DetalleVenta)
                    .ToList();
            }
            else
            {
                return query
                    .Where(v => v.NumeroVenta == numeroVenta)
                    .Include(tdv => tdv.IdTipoDocumentoVentaNavigation)
                    .Include(u => u.IdUsuarioNavigation)
                    .Include(dv => dv.DetalleVenta)
                    .ToList();
            }
        }

        public async Task<Venta> Detalle(string numeroVenta)
        {
            IQueryable<Venta> query = await _unitOfWork.Venta.ConsultAsync(v =>
                v.NumeroVenta == numeroVenta
            );
            return query
                .Include(tdv => tdv.IdTipoDocumentoVentaNavigation)
                .Include(u => u.IdUsuarioNavigation)
                .Include(dv => dv.DetalleVenta)
                .First();
        }

        public async Task<List<DetalleVenta>> Reporte(string fechaIncio, string fechaFin)
        {
            var fecha_inicio = DateTime.ParseExact(
                fechaIncio,
                "dd/MM/yyyy",
                new CultureInfo("es-PE")
            );
            var fecha_fin = DateTime.ParseExact(fechaFin, "dd/MM/yyyy", new CultureInfo("es-PE"));

            var lista = await _unitOfWork.Venta.ReportAsync(fecha_inicio, fecha_fin);

            return lista;
        }
    }
}
