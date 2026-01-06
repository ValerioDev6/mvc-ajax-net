using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SISTEMA_VENTAS.Web.Models.ViewModels
{
    public class VMVenta
    {
        public int IdVenta { get; set; }

        public string NumeroVenta { get; set; } = null!;

        public int IdTipoDocumentoVenta { get; set; }
        public string? TipoDocumentoVenta { get; set; }

        public int IdUsuario { get; set; }
        public string? Usuario { get; set; }

        public string DocumentoCliente { get; set; } = null!;

        public string NombreCliente { get; set; } = null!;

        public decimal SubTotal { get; set; }

        public decimal ImpuestoTotal { get; set; }

        public decimal Total { get; set; }

        public DateTime FechaRegistro { get; set; }

        public virtual ICollection<VMDetalleVenta>? DetalleVentas { get; set; }
    }
}
