using Microsoft.CodeAnalysis.CSharp.Syntax;
using SISTEMA_VENTAS.BLL.Interfaces;
using SISTEMA_VENTAS.DAL.Implementation;
using SISTEMA_VENTAS.DAL.Interfaces;
using SISTEMA_VENTAS.DOMAIN.Entities;

namespace SISTEMA_VENTAS.BLL.Services;

public class MenuService : IMenuService
{
    private readonly IUnitOfWork _unitOfWork;

    public MenuService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<Menu>> ObtenerMenus(int IdUsuario)
    {
        try
        {
            var tbUsuario = await _unitOfWork.Usuario.ConsultAsync(u => u.IdUsuario == IdUsuario);
            var tbRolMenu = await _unitOfWork.RolMenu.ConsultAsync();
            var tbMenu = await _unitOfWork.Menu.ConsultAsync();

            IQueryable<Menu> MenuPadre = (
                from u in tbUsuario
                join rm in tbRolMenu on u.IdRol equals rm.IdRol
                join m in tbMenu on rm.IdMenu equals m.IdMenu
                join mpadre in tbMenu on m.IdMenuPadre equals mpadre.IdMenu
                select mpadre
            )
                .Distinct()
                .AsQueryable();
            IQueryable<Menu> MenuHijos = (
                from u in tbUsuario
                join rm in tbRolMenu on u.IdRol equals rm.IdRol
                join m in tbMenu on rm.IdMenu equals m.IdMenu
                where m.IdMenu != m.IdMenuPadre
                select m
            )
                .Distinct()
                .AsQueryable();

            List<Menu> ListaMenu = (
                from mpadre in MenuPadre
                select new Menu()
                {
                    Descripcion = mpadre.Descripcion,
                    Icono = mpadre.Icono,
                    Controlador = mpadre.Controlador,
                    PaginaAccion = mpadre.PaginaAccion,
                    InverseIdMenuPadreNavigation = (
                        from mhijo in MenuHijos
                        where mhijo.IdMenuPadre == mpadre.IdMenu
                        select mhijo
                    ).ToList(),
                }
            ).ToList();

            return ListaMenu;
        }
        catch
        {
            throw;
        }
    }
}
