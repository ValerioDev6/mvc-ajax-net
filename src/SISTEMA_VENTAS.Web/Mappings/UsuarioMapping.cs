using Mapster;
using SISTEMA_VENTAS.DOMAIN.Entities;
using SISTEMA_VENTAS.Web.Models.ViewModels;

namespace SISTEMA_VENTAS.Web.Mappings
{
    public class UsuarioMapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config
                .NewConfig<Usuario, VMUsuario>()
                .Map(dest => dest.EsActivo, src => src.EsActivo ? 1 : 0)
                .Map(dest => dest.NombreRol, src => src.IdRolNavigation.Descripcion);

            config
                .NewConfig<VMUsuario, Usuario>()
                .Map(dest => dest.EsActivo, src => src.EsActivo == 1)
                .Ignore(dest => dest.IdRolNavigation)
                .Ignore(dest => dest.Venta)
                .Ignore(dest => dest.FechaRegistro)
                .Ignore(dest => dest.Clave)
                .Ignore(dest => dest.NombreFoto!);
        }
    }
}
