using SISTEMA_VENTAS.DOMAIN.Entities;

namespace SISTEMA_VENTAS.BLL.Interfaces;

public interface IRolService
{
    Task<List<Rol>> ListAsync();
}
