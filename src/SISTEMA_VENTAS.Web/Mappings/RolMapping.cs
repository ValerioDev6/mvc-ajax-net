using Mapster;
using SISTEMA_VENTAS.DOMAIN.Entities;
using SISTEMA_VENTAS.Web.Models.ViewModels;

namespace SISTEMA_VENTAS.Web.Mappings;

public class RolMapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Rol, VMRol>();
        config.NewConfig<VMRol, Rol>();
    }
}
