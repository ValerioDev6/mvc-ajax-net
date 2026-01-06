using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Mapster;
using SISTEMA_VENTAS.DOMAIN.Entities;
using SISTEMA_VENTAS.Web.Models.ViewModels;

namespace SISTEMA_VENTAS.Web.Mappings
{
    public class DetalleVentaMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            var culturaPeru = new CultureInfo("es-PE");
            config
                .NewConfig<DetalleVenta, VMDetalleVenta>()
                .Map(dest => dest.Precio, src => Convert.ToString(src.Precio, culturaPeru))
                .Map(dest => dest.Total, src => Convert.ToString(src.Total, culturaPeru));

            config
                .NewConfig<VMDetalleVenta, DetalleVenta>()
                .Map(dest => dest.Precio, src => Convert.ToDecimal(src.Precio, culturaPeru))
                .Map(dest => dest.Total, src => Convert.ToDecimal(src.Total, culturaPeru));

            config
                .NewConfig<DetalleVenta, VMReporteVenta>()
                .Map(
                    dest => dest.FechaRegistro,
                    src => src.IdVentaNavigation.FechaRegistro.ToString("dd/MM/yyyy")
                )
                .Map(dest => dest.NumeroVenta, src => src.IdVentaNavigation.NumeroVenta)
                .Map(
                    dest => dest.TipoDocumento,
                    src => src.IdVentaNavigation.IdTipoDocumentoVentaNavigation.Descripcion
                )
                .Map(dest => dest.DocumentoCliente, src => src.IdVentaNavigation.DocumentoCliente)
                .Map(dest => dest.NombreCliente, src => src.IdVentaNavigation.NombreCliente)
                .Map(
                    dest => dest.SubTotalVenta,
                    src => Convert.ToString(src.IdVentaNavigation.SubTotal, culturaPeru)
                )
                .Map(
                    dest => dest.ImpuestoTotalVenta,
                    src => Convert.ToString(src.IdVentaNavigation.ImpuestoTotal, culturaPeru)
                )
                .Map(
                    dest => dest.TotalVenta,
                    src => Convert.ToString(src.IdVentaNavigation.Total, culturaPeru)
                )
                .Map(dest => dest.Producto, src => src.DescripcionProducto)
                .Map(dest => dest.Precio, src => Convert.ToString(src.Precio, culturaPeru))
                .Map(dest => dest.Total, src => Convert.ToString(src.Total, culturaPeru));
        }
    }
}
