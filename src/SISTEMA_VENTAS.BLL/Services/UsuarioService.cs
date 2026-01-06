using System.Net;
using System.Runtime.CompilerServices;
using System.Security.Policy;
using System.Text;
using Microsoft.EntityFrameworkCore;
using SISTEMA_VENTAS.BLL.Interfaces;
using SISTEMA_VENTAS.DAL.Interfaces;
using SISTEMA_VENTAS.DOMAIN.Entities;

namespace SISTEMA_VENTAS.BLL.Services;

public class UsuarioService : IusuarioService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICloudinaryService _cloudinaryService;
    private readonly IUtilityService _utilityService;
    private readonly ICorreoService _correoService;

    public UsuarioService(
        IUnitOfWork unitOfWork,
        ICloudinaryService cloudinaryService,
        IUtilityService utilityService,
        ICorreoService correoService
    )
    {
        _unitOfWork = unitOfWork;
        _cloudinaryService = cloudinaryService;
        _utilityService = utilityService;
        _correoService = correoService;
    }

    public async Task<List<Usuario>> ListaAsync()
    {
        var query = await _unitOfWork.Usuario.ConsultAsync();
        return query.Include(r => r.IdRolNavigation).ToList();
    }

    public async Task<Usuario> Crear(
        Usuario entity,
        Stream Foto = null!,
        string NombreFoto = "",
        string UrlPlantillaCorreo = ""
    )
    {
        var usuario_exists = await _unitOfWork.Usuario.GetEntityAsync(u =>
            u.Correo == entity.Correo
        );

        if (usuario_exists != null)
        {
            throw new TaskCanceledException("El correo ya existe");
        }

        try
        {
            string clave_generada = _utilityService.GenerateKey();
            entity.Clave = _utilityService.ConvertSha256(clave_generada);

            // Subir imagen y obtener URL + PublicId
            if (Foto != null)
            {
                var (urlFoto, publicId) = await _cloudinaryService.SubirImagenUsuario(
                    Foto,
                    NombreFoto
                );
                entity.UrlFoto = urlFoto;
                entity.NombreFoto = publicId;
            }

            var usuario_creado = await _unitOfWork.Usuario.CreateAsync(entity);

            if (usuario_creado.IdUsuario == 0)
            {
                throw new TaskCanceledException("No se pudo crear el usuario");
            }

            // Enviar correo si hay plantilla
            if (!string.IsNullOrEmpty(UrlPlantillaCorreo))
            {
                try
                {
                    string urlCorreoConDatos = UrlPlantillaCorreo
                        .Replace("[correo]", usuario_creado.Correo)
                        .Replace("[clave]", clave_generada);

                    using var httpClient = new HttpClient();
                    var response = await httpClient.GetAsync(urlCorreoConDatos);

                    if (response.IsSuccessStatusCode)
                    {
                        string htmlCorreo = await response.Content.ReadAsStringAsync();

                        if (!string.IsNullOrEmpty(htmlCorreo))
                        {
                            await _correoService.SendCorreo(
                                usuario_creado.Correo,
                                "Cuenta Creada",
                                htmlCorreo
                            );
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Log del error pero no interrumpir el flujo
                    Console.WriteLine($"Error al enviar correo: {ex.Message}");
                }
            }

            // Obtener usuario con relación de Rol (UNA SOLA VEZ)
            var queryFinal = await _unitOfWork.Usuario.ConsultAsync(u =>
                u.IdUsuario == usuario_creado.IdUsuario
            );
            usuario_creado = queryFinal.Include(r => r.IdRolNavigation).First();

            return usuario_creado;
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<bool> ReestablecerClave(string Correo, string UrlPlantillaCorreo)
    {
        try
        {
            var usuario_encontrado = await _unitOfWork.Usuario.GetEntityAsync(u =>
                u.Correo == Correo
            );

            if (usuario_encontrado == null)
            {
                throw new TaskCanceledException("No encontramos ningún usuario asociado al correo");
            }

            string clave_generada = _utilityService.GenerateKey();
            usuario_encontrado.Clave = _utilityService.ConvertSha256(clave_generada);

            bool respuesta = await _unitOfWork.Usuario.UpdateAsync(usuario_encontrado);

            if (!respuesta)
            {
                throw new TaskCanceledException("No se pudo reestablecer la contraseña");
            }

            // Enviar correo con la nueva clave
            if (!string.IsNullOrEmpty(UrlPlantillaCorreo))
            {
                try
                {
                    // ✅ CORREGIDO: Reemplaza [correo] y [clave] (minúsculas)
                    UrlPlantillaCorreo = UrlPlantillaCorreo
                        .Replace("[correo]", Correo)
                        .Replace("[clave]", clave_generada);

                    using var httpClient = new HttpClient();
                    var response = await httpClient.GetAsync(UrlPlantillaCorreo);

                    if (response.IsSuccessStatusCode)
                    {
                        string htmlCorreo = await response.Content.ReadAsStringAsync();

                        if (!string.IsNullOrEmpty(htmlCorreo))
                        {
                            await _correoService.SendCorreo(
                                Correo,
                                "Contraseña Reestablecida",
                                htmlCorreo
                            );
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al enviar correo: {ex.Message}");
                }
            }

            return true;
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<Usuario> Editar(Usuario entity, Stream Foto = null!, string NombreFoto = "")
    {
        var usuario_encontrado = await _unitOfWork.Usuario.GetEntityAsync(u =>
            u.IdUsuario == entity.IdUsuario
        );

        if (usuario_encontrado == null)
        {
            throw new TaskCanceledException("El usuario no existe");
        }

        try
        {
            // Actualizar datos básicos
            usuario_encontrado.Nombre = entity.Nombre;
            usuario_encontrado.Correo = entity.Correo;
            usuario_encontrado.Telefono = entity.Telefono;
            usuario_encontrado.IdRol = entity.IdRol;

            // Si hay nueva foto
            if (Foto != null && !string.IsNullOrEmpty(NombreFoto))
            {
                // Eliminar foto anterior usando el PublicId guardado
                if (!string.IsNullOrEmpty(usuario_encontrado.NombreFoto))
                {
                    try
                    {
                        await _cloudinaryService.EliminarImagen(usuario_encontrado.NombreFoto);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error al eliminar imagen anterior: {ex.Message}");
                    }
                }

                // Subir nueva foto y obtener URL + PublicId
                var (urlFoto, publicId) = await _cloudinaryService.SubirImagenUsuario(
                    Foto,
                    NombreFoto
                );
                usuario_encontrado.UrlFoto = urlFoto;
                usuario_encontrado.NombreFoto = publicId;
            }

            // Actualizar en BD
            bool respuesta = await _unitOfWork.Usuario.UpdateAsync(usuario_encontrado);

            if (!respuesta)
            {
                throw new TaskCanceledException("No se pudo editar el usuario");
            }

            // Obtener usuario actualizado con relación de Rol
            var query = await _unitOfWork.Usuario.ConsultAsync(u =>
                u.IdUsuario == usuario_encontrado.IdUsuario
            );
            var usuario_editado = query.Include(r => r.IdRolNavigation).First();

            return usuario_editado;
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<Usuario> ObtenerPorId(int IdUsuario)
    {
        var query = await _unitOfWork.Usuario.ConsultAsync(u => u.IdUsuario == IdUsuario);

        var response = query.Include(r => r.IdRolNavigation).FirstOrDefault();

        return response!;
    }

    public async Task<Usuario> ObtenerUserPorCredenciales(string correo, string clave)
    {
        try
        {
            string clave_encriptada = _utilityService.ConvertSha256(clave);

            var query = await _unitOfWork.Usuario.ConsultAsync(u =>
                u.Correo.Equals(correo) && u.Clave.Equals(clave_encriptada)
            );

            var usuario_encontrado = query.Include(u => u.IdRolNavigation).FirstOrDefault();

            return usuario_encontrado!;
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<bool> GuardarPerfil(Usuario entity)
    {
        try
        {
            var usuario_encontrado = await _unitOfWork.Usuario.GetEntityAsync(u =>
                u.IdUsuario == entity.IdUsuario
            );

            if (usuario_encontrado == null)
                throw new TaskCanceledException("El usuario no existe");
            usuario_encontrado.Correo = entity.Correo;
            usuario_encontrado.Telefono = entity.Telefono;
            bool resposne = await _unitOfWork.Usuario.UpdateAsync(usuario_encontrado);

            return resposne;
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<bool> CambiarClave(int IdUsuario, string ClaveActual, string ClaveNueva)
    {
        try
        {
            var usuario_encontrado = await _unitOfWork.Usuario.GetEntityAsync(u =>
                u.IdUsuario == IdUsuario
            );

            if (usuario_encontrado == null)
                throw new TaskCanceledException("El usuario no existe");

            if (usuario_encontrado.Clave != _utilityService.ConvertSha256(ClaveActual))
                throw new TaskCanceledException("La contraseña ingresda actual no es correcta");

            usuario_encontrado.Clave = _utilityService.ConvertSha256(ClaveNueva);

            bool response = await _unitOfWork.Usuario.UpdateAsync(usuario_encontrado);

            return response;
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<bool> EliminarAsync(int IdUsuario)
    {
        try
        {
            var usuario_encontrado = await _unitOfWork.Usuario.GetEntityAsync(u =>
                u.IdUsuario == IdUsuario
            );
            if (usuario_encontrado == null)
            {
                throw new TaskCanceledException("El usuario no existe");
            }
            string nombreFoto = usuario_encontrado.NombreFoto!;
            bool response = await _unitOfWork.Usuario.DeleteAsync(usuario_encontrado);

            if (response)
            {
                await _cloudinaryService.EliminarImagen(nombreFoto);
            }

            return true;
        }
        catch (Exception)
        {
            throw;
        }
    }
}
