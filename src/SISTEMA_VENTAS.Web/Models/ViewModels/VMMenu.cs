using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SISTEMA_VENTAS.Web.Models.ViewModels
{
    public class VMMenu
    {
        public int IdMenu { get; set; }
        public string Descripcion { get; set; } = null!;
        public string? Icono { get; set; }

        public string? Controlador { get; set; }

        public List<VMMenu>? SubMenus { get; set; }
        public string? PaginaAccion { get; set; }
    }
}
