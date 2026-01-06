using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SISTEMA_VENTAS.DOMAIN.Entities;

namespace SISTEMA_VENTAS.BLL.Interfaces
{
    public interface IVentaService
    {
        Task<List<Producto>> ObtenerProduct(string busqueda);
        Task<Venta> Registrar(Venta entity);
        Task<List<Venta>> Historial(string numeroVenta, string fechaInicio, string fechaFin);
        Task<Venta> Detalle(string numeroVenta);
        Task<List<DetalleVenta>> Reporte(string fechaIncio, string fechaFin);
    }
}
