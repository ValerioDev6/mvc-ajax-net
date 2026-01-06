namespace SISTEMA_VENTAS.Web.Models.ViewModels;

public class VMUsuario
{
    public int IdUsuario { get; set; }

    public string Nombre { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public string? Telefono { get; set; }

    public int IdRol { get; set; }
    public string? NombreRol { get; set; }

    public string? UrlFoto { get; set; }
    public int EsActivo { get; set; }
}
