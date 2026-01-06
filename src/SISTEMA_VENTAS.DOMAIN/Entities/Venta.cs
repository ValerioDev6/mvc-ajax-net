namespace SISTEMA_VENTAS.DOMAIN.Entities;

public partial class Venta
{
    public int IdVenta { get; set; }

    public string NumeroVenta { get; set; } = null!;

    public int IdTipoDocumentoVenta { get; set; }

    public int IdUsuario { get; set; }

    public string DocumentoCliente { get; set; } = null!;

    public string NombreCliente { get; set; } = null!;

    public decimal SubTotal { get; set; }

    public decimal ImpuestoTotal { get; set; }

    public decimal Total { get; set; }

    public DateTime FechaRegistro { get; set; }

    public virtual ICollection<DetalleVenta> DetalleVenta { get; set; } = new List<DetalleVenta>();

    public virtual TipoDocumentoVenta IdTipoDocumentoVentaNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
