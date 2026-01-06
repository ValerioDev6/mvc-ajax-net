namespace SISTEMA_VENTAS.DOMAIN.Entities;

public partial class RolMenu
{
    public int IdRolMenu { get; set; }

    public int IdRol { get; set; }

    public int IdMenu { get; set; }

    public bool EsActivo { get; set; }

    public DateTime FechaRegistro { get; set; }

    public virtual Menu IdMenuNavigation { get; set; } = null!;

    public virtual Rol IdRolNavigation { get; set; } = null!;
}
