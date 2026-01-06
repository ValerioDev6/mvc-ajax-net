using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SISTEMA_VENTAS.Web.Models.ViewModels
{
    public class VMReporteVenta
    {
        public string? FechaRegistro { get; set; }
        public string NumeroVenta { get; set; } = null!;
        public string? TipoDocumento { get; set; }
        public string DocumentoCliente { get; set; } = null!;

        public string NombreCliente { get; set; } = null!;

        public decimal SubTotalVenta { get; set; }

        public decimal ImpuestoTotalVenta { get; set; }

        public decimal TotalVenta { get; set; }
        public string? Producto { get; set; }
        public string? Precio { get; set; }
        public string? Total { get; set; }
    }
}
