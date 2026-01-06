using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using Newtonsoft.Json;
using SISTEMA_VENTAS.BLL.Interfaces;
using SISTEMA_VENTAS.DOMAIN.Entities;
using SISTEMA_VENTAS.Web.Common.Response;
using SISTEMA_VENTAS.Web.Models.ViewModels;

[Authorize]
public class UsuarioController : Controller
{
    private readonly IMapper _mapper;
    private readonly IusuarioService _usuarioService;
    private readonly IRolService _rolService;

    public UsuarioController(IMapper mapper, IusuarioService usuarioService, IRolService rolService)
    {
        _mapper = mapper;
        _usuarioService = usuarioService;
        _rolService = rolService;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> ListaRoles()
    {
        var listaRoles = _mapper.Map<List<VMRol>>(await _rolService.ListAsync());
        return Json(new { data = listaRoles });
    }

    public async Task<IActionResult> ListaUsuarios()
    {
        try
        {
            var listaUsuarios = _mapper.Map<List<VMUsuario>>(await _usuarioService.ListaAsync());
            return Json(new { data = listaUsuarios });
        }
        catch (Exception ex)
        {
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new { mensaje = ex.Message }
            );
        }
    }

    [HttpPost]
    public async Task<IActionResult> Crear(IFormFile? foto, [FromForm] string modelo)
    {
        var genericResponse = new GenericResponse<VMUsuario>();

        try
        {
            // Deserializar el modelo JSON
            var vmUsuario = JsonConvert.DeserializeObject<VMUsuario>(modelo);

            if (vmUsuario == null)
            {
                genericResponse.Estado = false;
                genericResponse.Mensaje = "Modelo inválido";
                return Ok(genericResponse);
            }

            string nombreFoto = "";
            Stream? fotoStream = null;

            // Procesar la foto si existe
            if (foto != null && foto.Length > 0)
            {
                string nombreEnCodigo = Guid.NewGuid().ToString("N");
                string extension = Path.GetExtension(foto.FileName);
                nombreFoto = string.Concat(nombreEnCodigo, extension);
                fotoStream = foto.OpenReadStream();
            }

            // URL de la plantilla de correo
            string urlPlantillaCorreo =
                $"{Request.Scheme}://{Request.Host}/Correo/EnviarClave?correo=[correo]&clave=[clave]";
            // Convertir VMUsuario a Usuario usando Mapster
            var usuarioEntity = vmUsuario.Adapt<Usuario>();

            // Crear el usuario
            var usuarioCreado = await _usuarioService.Crear(
                usuarioEntity,
                fotoStream!,
                nombreFoto,
                urlPlantillaCorreo
            );

            // Convertir Usuario a VMUsuario
            var vmUsuarioCreado = usuarioCreado.Adapt<VMUsuario>();

            genericResponse.Estado = true;
            genericResponse.Objeto = vmUsuarioCreado;
        }
        catch (Exception ex)
        {
            genericResponse.Estado = false;
            genericResponse.Mensaje = ex.Message;
        }
        // return Json(StatusCodes.Status200OK, genericResponse);

        return StatusCode(StatusCodes.Status200OK, genericResponse);
    }

    [HttpPut]
    public async Task<IActionResult> Editar(IFormFile? foto, [FromForm] string modelo)
    {
        var genericResponse = new GenericResponse<VMUsuario>();

        try
        {
            // Deserializar el modelo JSON
            var vmUsuario = JsonConvert.DeserializeObject<VMUsuario>(modelo);

            if (vmUsuario == null)
            {
                genericResponse.Estado = false;
                genericResponse.Mensaje = "Modelo inválido";
                return Ok(genericResponse);
            }

            // Validar que el ID exista
            if (vmUsuario.IdUsuario == 0)
            {
                genericResponse.Estado = false;
                genericResponse.Mensaje = "ID de usuario requerido";
                return Ok(genericResponse);
            }

            string nombreFoto = "";
            Stream? fotoStream = null;

            // Procesar la foto si existe
            if (foto != null && foto.Length > 0)
            {
                string nombreEnCodigo = Guid.NewGuid().ToString("N");
                string extension = Path.GetExtension(foto.FileName);
                nombreFoto = string.Concat(nombreEnCodigo, extension);
                fotoStream = foto.OpenReadStream();
            }

            // Convertir VMUsuario a Usuario usando Mapster
            var usuarioEntity = vmUsuario.Adapt<Usuario>();

            // Editar el usuario
            var usuarioEditado = await _usuarioService.Editar(
                usuarioEntity,
                fotoStream!,
                nombreFoto
            );

            // Convertir Usuario a VMUsuario
            var vmUsuarioEditado = usuarioEditado.Adapt<VMUsuario>();

            genericResponse.Estado = true;
            genericResponse.Objeto = vmUsuarioEditado;
            genericResponse.Mensaje = "Usuario editado correctamente";
        }
        catch (Exception ex)
        {
            genericResponse.Estado = false;
            genericResponse.Mensaje = ex.Message;
        }

        return Ok(genericResponse);
    }

    public IActionResult Create()
    {
        return View();
    }

    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var usuario = await _usuarioService.ObtenerPorId(id);
            if (usuario == null)
            {
                TempData["Error"] = "Usuario no encontrado";
                return RedirectToAction("Index");
            }
            return View(usuario);
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction("Index");
        }
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(int id)
    {
        GenericResponse<string> genericResponse = new GenericResponse<string>();
        try
        {
            genericResponse.Estado = await _usuarioService.EliminarAsync(id);
            genericResponse.Mensaje = "Usuario eliminado correctamente";
        }
        catch (Exception ex)
        {
            genericResponse.Estado = false;
            genericResponse.Mensaje = ex.Message;
        }

        return Ok(genericResponse);
    }
}
