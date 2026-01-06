using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SISTEMA_VENTAS.BLL.Interfaces
{
    public interface IDashboardService
    {
        Task<int> TotalVentasUltimSemna();
        Task<string> TotalIngresosUltimaSemaana();
        Task<int> TotalProductos();
        Task<int> TotalCategorias();
        Task<Dictionary<string, int>> VentasUltimaSemana();
        Task<Dictionary<string, int>> ProductosTopUtlimaSemana();
    }
}
