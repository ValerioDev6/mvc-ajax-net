using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using SISTEMA_VENTAS.BLL.Interfaces;
using SISTEMA_VENTAS.DOMAIN.Entities;
using SISTEMA_VENTAS.Web.Common.Response;
using SISTEMA_VENTAS.Web.Models.ViewModels;

namespace SISTEMA_VENTAS.Web.Controllers;

public class ProductoController : Controller
{
    private readonly IProductService _productService;
    private readonly ICategoriaService _categoriaService;
    private readonly IMapper _mapper;

    public ProductoController(
        IProductService productService,
        ICategoriaService categoriaService,
        IMapper mapper
    )
    {
        _productService = productService;
        _categoriaService = categoriaService;
        _mapper = mapper;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> ListaProductos()
    {
        var response = new GenericResponse<List<VMProducto>>();

        try
        {
            var lista = await _productService.ListaAsync();
            response.Estado = true;
            response.Objeto = _mapper.Map<List<VMProducto>>(lista);
        }
        catch (Exception ex)
        {
            response.Estado = false;
            response.Mensaje = ex.Message;
        }

        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromForm] IFormFile imagen, [FromForm] string modelo)
    {
        var response = new GenericResponse<VMProducto>();

        try
        {
            var vmProducto = Newtonsoft.Json.JsonConvert.DeserializeObject<VMProducto>(modelo);

            var nombreImagen = "";
            Stream imagenStream = null!;

            if (imagen != null)
            {
                string nombre_en_codigo = Guid.NewGuid().ToString("N");
                string extension = Path.GetExtension(imagen.FileName);
                nombreImagen = string.Concat(nombre_en_codigo, extension);
                imagenStream = imagen.OpenReadStream();
            }

            var producto_creado = await _productService.CreateAsync(
                _mapper.Map<Producto>(vmProducto!),
                imagenStream!,
                nombreImagen
            );

            vmProducto = _mapper.Map<VMProducto>(producto_creado);

            response.Estado = true;
            response.Objeto = vmProducto;
            response.Mensaje = "Producto creado exitosamente";
        }
        catch (Exception ex)
        {
            response.Estado = false;
            response.Mensaje = $"{ex.Message} | Inner: {ex.InnerException?.Message}";
        }

        return Ok(response);
    }

    [HttpGet]
    public async Task<IActionResult> GetById(int id)
    {
        var response = new GenericResponse<VMProducto>();

        try
        {
            var producto = await _productService.GetByIdAsync(id);
            response.Estado = true;
            response.Objeto = _mapper.Map<VMProducto>(producto);
        }
        catch (Exception ex)
        {
            response.Estado = false;
            response.Mensaje = ex.Message;
        }

        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> Editar([FromForm] IFormFile imagen, [FromForm] string modelo)
    {
        var response = new GenericResponse<VMProducto>();

        try
        {
            var vmProducto = Newtonsoft.Json.JsonConvert.DeserializeObject<VMProducto>(modelo);

            Stream imagenStream = null!;
            string nombreImagen = "";

            if (imagen != null)
            {
                string nombre_en_codigo = Guid.NewGuid().ToString("N");
                string extension = Path.GetExtension(imagen.FileName);
                nombreImagen = string.Concat(nombre_en_codigo, extension);
                imagenStream = imagen.OpenReadStream();
            }

            var producto_editado = await _productService.EditarAsync(
                _mapper.Map<Producto>(vmProducto!),
                imagenStream
            );

            vmProducto = _mapper.Map<VMProducto>(producto_editado);

            response.Estado = true;
            response.Objeto = vmProducto;
            response.Mensaje = "Producto actualizado exitosamente";
        }
        catch (Exception ex)
        {
            response.Estado = false;
            response.Mensaje = ex.Message;
        }

        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> Eliminar(int id)
    {
        var response = new GenericResponse<string>();

        try
        {
            var resultado = await _productService.EliminarAsync(id);

            if (resultado)
            {
                response.Estado = true;
                response.Mensaje = "Producto eliminado exitosamente";
            }
            else
            {
                response.Estado = false;
                response.Mensaje = "No se pudo eliminar el producto";
            }
        }
        catch (Exception ex)
        {
            response.Estado = false;
            response.Mensaje = ex.Message;
        }

        return Ok(response);
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerCategorias()
    {
        var response = new GenericResponse<List<VMCategoria>>();

        try
        {
            var lista = await _categoriaService.ListaAsync();
            var listaActivas = lista.Where(c => c.EsActivo == true).ToList();

            response.Estado = true;
            response.Objeto = _mapper.Map<List<VMCategoria>>(listaActivas);
        }
        catch (Exception ex)
        {
            response.Estado = false;
            response.Mensaje = ex.Message;
        }

        return Ok(response);
    }
}
