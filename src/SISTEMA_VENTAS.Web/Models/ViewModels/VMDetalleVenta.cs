using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SISTEMA_VENTAS.Web.Models.ViewModels
{
    public class VMDetalleVenta
    {
        public int IdProducto { get; set; }

        public string? MarcaProducto { get; set; }

        public string DescripcionProducto { get; set; } = null!;

        public string? CategoriaProducto { get; set; }

        public int Cantidad { get; set; }

        public decimal Precio { get; set; }

        public decimal Total { get; set; }
    }
}
