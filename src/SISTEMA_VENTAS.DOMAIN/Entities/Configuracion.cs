namespace SISTEMA_VENTAS.DOMAIN.Entities;

public partial class Configuracion
{
    public int IdConfiguracion { get; set; }

    public string Recurso { get; set; } = null!;

    public string Propiedad { get; set; } = null!;

    public string? Valor { get; set; }

    public DateTime FechaRegistro { get; set; }
}
