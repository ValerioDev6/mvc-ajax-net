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
    public class VentaMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            var culturaPeru = new CultureInfo("es-PE");

            config
                .NewConfig<Venta, VMVenta>()
                .Map(
                    dest => dest.TipoDocumentoVenta,
                    src => src.IdTipoDocumentoVentaNavigation.Descripcion
                )
                .Map(dest => dest.Usuario, src => src.IdUsuarioNavigation.Nombre)
                .Map(dest => dest.SubTotal, src => Convert.ToString(src.SubTotal, culturaPeru))
                .Map(
                    dest => dest.ImpuestoTotal,
                    src => Convert.ToString(src.ImpuestoTotal, culturaPeru)
                )
                .Map(dest => dest.Total, src => Convert.ToString(src.Total, culturaPeru))
                .Map(dest => dest.FechaRegistro, src => src.FechaRegistro.ToString("dd/MM/yyyy"));

            config
                .NewConfig<VMVenta, Venta>()
                .Map(dest => dest.SubTotal, src => Convert.ToDecimal(src.SubTotal, culturaPeru))
                .Map(
                    dest => dest.ImpuestoTotal,
                    src => Convert.ToDecimal(src.ImpuestoTotal, culturaPeru)
                )
                .Map(dest => dest.Total, src => Convert.ToDecimal(src.Total, culturaPeru));
        }
    }
}
