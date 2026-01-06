namespace SISTEMA_VENTAS.Web.Models.ViewModels;

public class VMNegocio
{
    public int IdNegocio { get; set; }

    public string? UrlLogo { get; set; }

    public string NumeroDocumento { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Correo { get; set; }

    public string? Direccion { get; set; }

    public string? Telefono { get; set; }

    public decimal PorcentajeImpuesto { get; set; }

    public string SimboloMoneda { get; set; } = null!;
}
