using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mapster;
using SISTEMA_VENTAS.DOMAIN.Entities;
using SISTEMA_VENTAS.Web.Models.ViewModels;

namespace SISTEMA_VENTAS.Web.Mappings
{
    public class MenuMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config
                .NewConfig<Menu, VMMenu>()
                .Map(dest => dest.SubMenus, src => src.InverseIdMenuPadreNavigation);
        }
    }
}
