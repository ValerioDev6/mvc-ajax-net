using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using SISTEMA_VENTAS.BLL.Interfaces;
using SISTEMA_VENTAS.Web.Models.ViewModels;

namespace SISTEMA_VENTAS.Web.Common.ViewComponents;

public class SidebarMenuViewComponent : ViewComponent
{
    private readonly IMenuService _menuService;
    private readonly IMapper _mapper;

    public SidebarMenuViewComponent(IMenuService menuService, IMapper mapper)
    {
        _menuService = menuService;
        _mapper = mapper;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var claimUser = HttpContext.User;
        List<VMMenu> listaMenus;
        if (claimUser.Identity!.IsAuthenticated)
        {
            string? IdUsuario = claimUser
                .Claims.Where(c => c.Type == ClaimTypes.NameIdentifier)
                .Select(c => c.Value)
                .SingleOrDefault();

            listaMenus = _mapper.Map<List<VMMenu>>(
                await _menuService.ObtenerMenus(int.Parse(IdUsuario!))
            );
        }
        else
        {
            listaMenus = new List<VMMenu> { };
        }

        return View(listaMenus);
    }
}
