using Microsoft.AspNetCore.Mvc;

namespace SISTEMA_VENTAS.Web.Controllers;

public class CorreoController : Controller
{
    public IActionResult EnviarClave(string correo, string clave)
    {
        ViewData["Correo"] = correo;
        ViewData["Clave"] = clave;
        ViewData["Url"] = $"{this.Request.Scheme}://{this.Request.Host}";

        return View();
    }

    public IActionResult ReestablecerClave(string correo, string clave)
    {
        ViewData["Correo"] = correo;
        ViewData["Clave"] = clave;
        ViewData["Url"] = $"{this.Request.Scheme}://{this.Request.Host}";

        return View();
    }
}
