using SISTEMA_VENTAS.DOMAIN.Entities;

namespace SISTEMA_VENTAS.BLL.Interfaces;

public interface IusuarioService
{
    Task<List<Usuario>> ListaAsync();

    Task<Usuario> Crear(
        Usuario entity,
        Stream Foto = null!,
        string NombreFoto = "",
        string UrlPlantillaCorreo = ""
    );
    Task<Usuario> Editar(Usuario entity, Stream Foto = null!, string NombreFoto = "");
    Task<bool> EliminarAsync(int IdUsuario);
    Task<Usuario> ObtenerUserPorCredenciales(string corre, string clave);
    Task<Usuario> ObtenerPorId(int IdUsuario);
    Task<bool> GuardarPerfil(Usuario entity);
    Task<bool> CambiarClave(int IdUsuario, string ClaveActual, string ClaveNueva);
    Task<bool> ReestablecerClave(string Correo, string UrlPlantillaCorreo);
}
