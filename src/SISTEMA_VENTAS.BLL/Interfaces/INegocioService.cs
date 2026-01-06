using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SISTEMA_VENTAS.DOMAIN.Entities;

namespace SISTEMA_VENTAS.BLL.Interfaces
{
    public interface INegocioService
    {
        Task<Negocio> ObtenerAsync();

        Task<Negocio> SaveChangesAsync(Negocio entity, Stream Logo = null!, string NombreLogo = "");
    }
}
