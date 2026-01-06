using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using SISTEMA_VENTAS.BLL.Interfaces;
using SISTEMA_VENTAS.DOMAIN.Entities;
using SISTEMA_VENTAS.Web.Common.Response;
using SISTEMA_VENTAS.Web.Models.ViewModels;

namespace SISTEMA_VENTAS.Web.Controllers;

public class VentaController : Controller
{
    private readonly IVentaService _ventaService;

    private readonly ITipoDocumentoVentaService _tipoDocumentoVentaService;

    private readonly IMapper _mapper;

    public VentaController(
        IVentaService ventaService,
        ITipoDocumentoVentaService tipoDocumentoVentaService,
        IMapper mapper
    )
    {
        _ventaService = ventaService;
        _tipoDocumentoVentaService = tipoDocumentoVentaService;
        _mapper = mapper;
    }

    public IActionResult NuevaVenta()
    {
        return View();
    }

    public IActionResult HistorialVenta()
    {
        return View();
    }

    public IActionResult ReporteVenta()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Historial(
        string numeraVenta,
        string fechaIncio,
        string fechaFin
    )
    {
        var vmHistorialVenta = _mapper.Map<List<VMVenta>>(
            await _ventaService.Historial(numeraVenta, fechaIncio, fechaFin)
        );

        return Json(new { data = vmHistorialVenta });
    }

    [HttpGet]
    public async Task<IActionResult> ListaTipoDocumentoVenta()
    {
        var response = new GenericResponse<List<VMTipoDocumentoVenta>>();

        try
        {
            var lista = await _tipoDocumentoVentaService.ListaAsync();
            response.Estado = true;
            response.Objeto = _mapper.Map<List<VMTipoDocumentoVenta>>(lista);
        }
        catch (Exception ex)
        {
            response.Estado = false;
            response.Mensaje = ex.Message;
        }

        return Ok(response);
    }

    [HttpGet]
    public async Task<IActionResult> Reporte(string fechaIncio, string fechaFin)
    {
        var response = new GenericResponse<List<VMDetalleVenta>>();

        try
        {
            var lista = await _ventaService.Reporte(fechaIncio, fechaFin);
            response.Estado = true;
            response.Objeto = _mapper.Map<List<VMDetalleVenta>>(lista);
        }
        catch (Exception ex)
        {
            response.Estado = false;
            response.Mensaje = ex.Message;
        }

        return Ok(response);
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerProducto(string busqueda)
    {
        var response = new GenericResponse<List<VMProducto>>();

        try
        {
            var productos = await _ventaService.ObtenerProduct(busqueda);
            response.Estado = true;
            response.Objeto = _mapper.Map<List<VMProducto>>(productos);
        }
        catch (Exception ex)
        {
            response.Estado = false;
            response.Mensaje = ex.Message;
        }

        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> RegistrarVenta([FromBody] VMVenta modelo)
    {
        var response = new GenericResponse<VMVenta>();
        try
        {
            modelo.IdUsuario = 1;

            var venta_creada = await _ventaService.Registrar(_mapper.Map<Venta>(modelo));
            modelo = _mapper.Map<VMVenta>(venta_creada);

            response.Estado = true;
            response.Objeto = modelo;
        }
        catch (Exception ex)
        {
            response.Estado = false;
            response.Mensaje = ex.Message;
        }

        return Json(response);
    }

    [HttpGet]
    public async Task<IActionResult> Detalle(string numeroVenta)
    {
        var response = new GenericResponse<VMVenta>();

        try
        {
            var venta = await _ventaService.Detalle(numeroVenta);

            if (venta == null)
            {
                response.Estado = false;
                response.Mensaje = "No se encontró la venta";
            }
            else
            {
                response.Estado = true;
                response.Objeto = _mapper.Map<VMVenta>(venta);
            }
        }
        catch (Exception ex)
        {
            response.Estado = false;
            response.Mensaje = ex.Message;
        }

        return Ok(response);
    }
}
