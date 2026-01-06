using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace SISTEMA_VENTAS.Web.Common.ViewComponents;

public class MenuViewComponent : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var claimUser = HttpContext.User;
        var nameUser = "";
        var urlPhotoUser = "";
        var nameRole = "";

        if (claimUser.Identity!.IsAuthenticated)
        {
            nameUser =
                claimUser
                    .Claims.Where(c => c.Type == ClaimTypes.Name)
                    .Select(c => c.Value)
                    .SingleOrDefault()
                ?? "";

            urlPhotoUser = ((ClaimsIdentity)claimUser.Identity).FindFirst("UrlFoto")?.Value ?? "";
            nameRole = ((ClaimsIdentity)claimUser.Identity).FindFirst("NombreRol")?.Value ?? "";
        }
        ViewData["nombreUsuario"] = nameUser;
        ViewData["urlFotoUsuario"] = urlPhotoUser;
        ViewData["NombreRol"] = nameRole;
        return View();
    }
}
