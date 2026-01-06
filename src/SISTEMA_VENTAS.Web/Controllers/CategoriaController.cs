using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using SISTEMA_VENTAS.BLL.Interfaces;
using SISTEMA_VENTAS.DOMAIN.Entities;
using SISTEMA_VENTAS.Web.Common.Response;
using SISTEMA_VENTAS.Web.Models.ViewModels;

public class CategoriaController : Controller
{
    private readonly ICategoriaService _categoriaService;
    private readonly IMapper _mapper;

    public CategoriaController(ICategoriaService categoriaService, IMapper mapper)
    {
        _categoriaService = categoriaService;
        _mapper = mapper;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetCategorias()
    {
        try
        {
            var listaCategorias = await _categoriaService.ListaAsync();
            var listaVM = _mapper.Map<List<VMCategoria>>(listaCategorias);
            return Json(new { data = listaVM });
        }
        catch (Exception ex)
        {
            return Json(new { data = new List<VMCategoria>(), error = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var listaCategorias = await _categoriaService.ListaAsync();
            var categoria = listaCategorias.FirstOrDefault(c => c.IdCategoria == id);

            if (categoria == null)
            {
                return Json(new { success = false, message = "Categoría no encontrada" });
            }

            var categoriaVM = _mapper.Map<VMCategoria>(categoria);
            return Json(new { success = true, data = categoriaVM });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] VMCategoria model)
    {
        try
        {
            var categoria = _mapper.Map<Categoria>(model);
            var categoriaCreada = await _categoriaService.CrearAsync(categoria);

            return Json(new { success = true, message = "Categoría creada exitosamente" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Editar([FromBody] VMCategoria model)
    {
        try
        {
            var categoria = _mapper.Map<Categoria>(model);
            var categoriaEditada = await _categoriaService.EditarAsync(categoria);

            return Json(new { success = true, message = "Categoría actualizada exitosamente" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Eliminar(int id)
    {
        var genericResponse = new GenericResponse<string>();

        try
        {
            var resultado = await _categoriaService.EliminarAsync(id);

            if (resultado)
            {
                genericResponse.Estado = true;
                genericResponse.Mensaje = "Categoría eliminada exitosamente";
            }
            else
            {
                genericResponse.Estado = false;
                genericResponse.Mensaje = "No se pudo eliminar la categoría";
            }
        }
        catch (Exception ex)
        {
            genericResponse.Estado = false;
            genericResponse.Mensaje = ex.Message;
        }

        return Ok(genericResponse);
    }
}
