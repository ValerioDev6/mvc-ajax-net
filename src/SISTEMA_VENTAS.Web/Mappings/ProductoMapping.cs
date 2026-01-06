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
    public class ProductoMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            var culturaPeru = new CultureInfo("es-PE");

            config
                .NewConfig<Producto, VMProducto>()
                .Map(dest => dest.EsActivo, src => src.EsActivo == true ? 1 : 0)
                .Map(dest => dest.NombreCategoria, src => src.IdCategoriaNavigation.Descripcion)
                .Map(dest => dest.Precio, src => Convert.ToString(src.Precio, culturaPeru));

            config
                .NewConfig<VMProducto, Producto>()
                .Map(dest => dest.EsActivo, src => src.EsActivo == 1 ? true : false)
                .Ignore(dest => dest.IdCategoria)
                .Map(dest => dest.Precio, src => Convert.ToString(src.Precio, culturaPeru));
        }
    }
}
