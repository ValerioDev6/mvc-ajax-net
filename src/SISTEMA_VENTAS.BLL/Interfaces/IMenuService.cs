using SISTEMA_VENTAS.DOMAIN.Entities;

namespace SISTEMA_VENTAS.BLL.Interfaces;

public interface IMenuService
{
    Task<List<Menu>> ObtenerMenus(int IdUsuario);
}
