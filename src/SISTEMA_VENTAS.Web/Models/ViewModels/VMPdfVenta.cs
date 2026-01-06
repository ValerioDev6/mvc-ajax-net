using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SISTEMA_VENTAS.Web.Models.ViewModels
{
    public class VMPdfVenta
    {
        public VMNegocio? Negocio { get; set; }
        public VMVenta? Venta { get; set; }
    }
}
