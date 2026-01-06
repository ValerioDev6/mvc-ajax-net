using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using MapsterMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SISTEMA_VENTAS.BLL.Interfaces;
using SISTEMA_VENTAS.DOMAIN.Entities;
using SISTEMA_VENTAS.Web.Common.Response;
using SISTEMA_VENTAS.Web.Models;
using SISTEMA_VENTAS.Web.Models.ViewModels;

namespace SISTEMA_VENTAS.Web.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly IDashboardService _dashboardService;
    private readonly IMapper _mapper;

    private readonly IusuarioService _usuarioService;

    public HomeController(
        IDashboardService dashboardService,
        IMapper mapper,
        IusuarioService usuarioService
    )
    {
        _dashboardService = dashboardService;
        _mapper = mapper;
        _usuarioService = usuarioService;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(
            new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier }
        );
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerResumen()
    {
        var response = new GenericResponse<VMDashboard>();
        try
        {
            var VMDashboard = new VMDashboard();
            VMDashboard.TotalVentas = await _dashboardService.TotalVentasUltimSemna();
            VMDashboard.TotalIngresos = await _dashboardService.TotalIngresosUltimaSemaana();
            VMDashboard.TotalProductos = await _dashboardService.TotalProductos();
            VMDashboard.TotalCategorias = await _dashboardService.TotalCategorias();
            var listaVentasSemana = new List<VMVentaSemana>();
            var listaProductSemana = new List<VMProductosSemana>();

            foreach (KeyValuePair<string, int> item in await _dashboardService.VentasUltimaSemana())
            {
                listaVentasSemana.Add(new VMVentaSemana() { Fecha = item.Key, Total = item.Value });
            }
            foreach (
                KeyValuePair<string, int> item in await _dashboardService.ProductosTopUtlimaSemana()
            )
            {
                listaProductSemana.Add(
                    new VMProductosSemana() { Producto = item.Key, Cantidad = item.Value }
                );
            }

            VMDashboard.VentasUltimaSemana = listaVentasSemana;
            VMDashboard.ProductosTopUltimaSemana = listaProductSemana;

            response.Estado = true;
            response.Objeto = VMDashboard;
        }
        catch (Exception ex)
        {
            response.Estado = false;
            response.Mensaje = ex.Message;
        }

        return Ok(response);
    }

    public IActionResult Profile()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerUsuarios()
    {
        var response = new GenericResponse<VMUsuario>();
        try
        {
            var claimUser = HttpContext.User;
            string? idUsuario = claimUser
                .Claims.Where(c => c.Type == ClaimTypes.NameIdentifier)
                .Select(c => c.Value)
                .SingleOrDefault();

            if (string.IsNullOrEmpty(idUsuario))
            {
                response.Estado = false;
                response.Mensaje = "Usuario no identificado";
                return Ok(response);
            }

            var usuario = _mapper.Map<VMUsuario>(
                await _usuarioService.ObtenerPorId(int.Parse(idUsuario))
            );

            response.Estado = true;
            response.Objeto = usuario;
        }
        catch (Exception ex)
        {
            response.Estado = false;
            response.Mensaje = ex.Message;
        }

        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> GuardarPerfil([FromBody] VMUsuario modelo)
    {
        var response = new GenericResponse<VMUsuario>();
        try
        {
            var claimUser = HttpContext.User;
            string? idUsuario = claimUser
                .Claims.Where(c => c.Type == ClaimTypes.NameIdentifier)
                .Select(c => c.Value)
                .SingleOrDefault();

            if (string.IsNullOrEmpty(idUsuario))
            {
                response.Estado = false;
                response.Mensaje = "Usuario no identificado";
                return Ok(response);
            }
            var entidad = _mapper.Map<Usuario>(modelo);
            entidad.IdUsuario = int.Parse(idUsuario);
            bool result = await _usuarioService.GuardarPerfil(entidad);

            response.Estado = true;
        }
        catch (Exception ex)
        {
            response.Estado = false;
            response.Mensaje = ex.Message;
        }

        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> CambiarClave([FromBody] VMCambiarClave modelo)
    {
        var response = new GenericResponse<bool>();

        try
        {
            var claimUser = HttpContext.User;
            string? idUsuario = claimUser
                .Claims.Where(c => c.Type == ClaimTypes.NameIdentifier)
                .Select(c => c.Value)
                .SingleOrDefault();

            var entidad = _mapper.Map<Usuario>(modelo);
            entidad.IdUsuario = int.Parse(idUsuario!);

            bool result = await _usuarioService.CambiarClave(
                int.Parse(idUsuario!),
                modelo.ClaveActual!,
                modelo.ClaveNueva!
            );

            response.Estado = true;
        }
        catch (Exception ex)
        {
            response.Estado = false;
            response.Mensaje = ex.Message;
        }

        return Ok(response);
    }
}
