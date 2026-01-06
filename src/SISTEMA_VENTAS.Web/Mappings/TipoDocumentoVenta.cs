using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mapster;
using SISTEMA_VENTAS.Web.Models.ViewModels;

namespace SISTEMA_VENTAS.Web.Mappings
{
    public class TipoDocumentoVenta : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<TipoDocumentoVenta, VMTipoDocumentoVenta>();

            config.NewConfig<VMTipoDocumentoVenta, TipoDocumentoVenta>();
        }
    }
}
