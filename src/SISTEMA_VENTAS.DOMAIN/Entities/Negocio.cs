namespace SISTEMA_VENTAS.DOMAIN.Entities;

public partial class Negocio
{
    public int IdNegocio { get; set; }

    public string? UrlLogo { get; set; }

    public string? NombreLogo { get; set; }

    public string NumeroDocumento { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Correo { get; set; }

    public string? Direccion { get; set; }

    public string? Telefono { get; set; }

    public decimal PorcentajeImpuesto { get; set; }

    public string SimboloMoneda { get; set; } = null!;

    public DateTime FechaRegistro { get; set; }
}
