using Newtonsoft.Json.Linq;

namespace SISTEMA_VENTAS.Web.Common.Response;

public class GenericResponse<T>
{
    public bool Estado { get; set; }
    public string? Mensaje { get; set; }
    public T? Objeto { get; set; }
    public List<T>? ListaObjeto { get; set; }
}
