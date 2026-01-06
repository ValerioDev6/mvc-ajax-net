using System.Text.Json;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Newtonsoft.Json;
using SISTEMA_VENTAS.BLL.Interfaces;
using SISTEMA_VENTAS.DAL.Implementation;
using SISTEMA_VENTAS.DOMAIN.Entities;
using SISTEMA_VENTAS.Web.Common.Response;
using SISTEMA_VENTAS.Web.Models.ViewModels;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace SISTEMA_VENTAS.Web.Controllers;

public class NegocioController : Controller
{
    private readonly IMapper _mapper;
    private readonly INegocioService _negocioService;
    private readonly ILogger<NegocioController> _logger;

    public NegocioController(
        IMapper mapper,
        INegocioService negocioService,
        ILogger<NegocioController> logger
    )
    {
        _mapper = mapper;
        _negocioService = negocioService;
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Obtener()
    {
        var vmNegocio = _mapper.Map<VMNegocio>(await _negocioService.ObtenerAsync());
        return Json(new { state = true, data = vmNegocio });
    }

    [HttpPost]
    public async Task<IActionResult> GuardarCambios(IFormFile? logo, [FromForm] string modelo)
    {
        var genericResponse = new GenericResponse<VMNegocio>();

        try
        {
            var vmNegocio = JsonSerializer.Deserialize<VMNegocio>(
                modelo,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            if (vmNegocio == null)
            {
                genericResponse.Estado = false;
                genericResponse.Mensaje = "Modelo inválido";
                return Ok(genericResponse);
            }

            string nombreLogo = "";
            Stream? logoStream = null;

            if (logo != null && logo.Length > 0)
            {
                string nombreEnCodigo = Guid.NewGuid().ToString("N");
                string extension = Path.GetExtension(logo.FileName);
                nombreLogo = string.Concat(nombreEnCodigo, extension);
                logoStream = logo.OpenReadStream();
            }

            var negocioEntity = vmNegocio.Adapt<Negocio>();

            var negocioActualizado = await _negocioService.SaveChangesAsync(
                negocioEntity,
                logoStream!,
                nombreLogo
            );

            var vmNegocioActualizado = negocioActualizado.Adapt<VMNegocio>();

            genericResponse.Estado = true;
            genericResponse.Objeto = vmNegocioActualizado;
            genericResponse.Mensaje = "Información actualizada correctamente";
        }
        catch (Exception ex)
        {
            genericResponse.Estado = false;
            genericResponse.Mensaje = ex.Message;
        }

        return Ok(genericResponse);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View("Error!");
    }
}
