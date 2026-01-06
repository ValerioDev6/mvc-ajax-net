using Mapster;
using SISTEMA_VENTAS.DOMAIN.Entities;
using SISTEMA_VENTAS.Web.Models.ViewModels;

namespace SISTEMA_VENTAS.Web.Mappings;

public class CategoriaMapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config
            .NewConfig<Categoria, VMCategoria>()
            .Map(dest => dest.EsActivo, src => src.EsActivo == true ? 1 : 0);
        config
            .NewConfig<VMCategoria, Categoria>()
            .Map(dest => dest.EsActivo, src => src.EsActivo == 1 ? true : false);
    }
}
