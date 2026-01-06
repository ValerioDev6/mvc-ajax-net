using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SISTEMA_VENTAS.BLL.Interfaces;
using SISTEMA_VENTAS.Web.Models.ViewModels;

namespace SISTEMA_VENTAS.Web.Controllers;

public class AuthController : Controller
{
    private readonly IusuarioService _usuarioService;

    public AuthController(IusuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    public IActionResult Login()
    {
        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            return RedirectToAction("Index", "Home");
        }
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(VMUsuarioLogin modelo)
    {
        if (!ModelState.IsValid)
        {
            return Json(
                new
                {
                    success = false,
                    mensaje = "Por favor complete todos los campos correctamente",
                }
            );
        }

        try
        {
            var usuario_encontrado = await _usuarioService.ObtenerUserPorCredenciales(
                modelo.Correo!,
                modelo.Clave!
            );

            if (usuario_encontrado == null)
            {
                return Json(new { success = false, mensaje = "Correo o contraseña incorrectos" });
            }

            // Verificar si el usuario está activo
            if (usuario_encontrado.EsActivo != true)
            {
                return Json(
                    new { success = false, mensaje = "Usuario inactivo. Contacte al administrador" }
                );
            }

            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.Name, usuario_encontrado.Nombre),
                new Claim(ClaimTypes.Email, usuario_encontrado.Correo),
                new Claim(ClaimTypes.NameIdentifier, usuario_encontrado.IdUsuario.ToString()),
                new Claim(ClaimTypes.Role, usuario_encontrado.IdRol.ToString()),
                new Claim("UrlFoto", usuario_encontrado.UrlFoto ?? ""),
                new Claim("NombreRol", usuario_encontrado.IdRolNavigation.Descripcion),
            };

            var claimsIdentity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var properties = new AuthenticationProperties()
            {
                AllowRefresh = true,
                IsPersistent = modelo.MantenerSession,
                ExpiresUtc = modelo.MantenerSession
                    ? DateTimeOffset.UtcNow.AddDays(7)
                    : DateTimeOffset.UtcNow.AddHours(8),
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                properties
            );

            return Json(
                new
                {
                    success = true,
                    mensaje = "Inicio de sesión exitoso",
                    redirectUrl = Url.Action("Index", "Home"),
                }
            );
        }
        catch
        {
            return Json(
                new
                {
                    success = false,
                    mensaje = "Ocurrió un error al iniciar sesión. Intente nuevamente",
                }
            );
        }
    }

    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login", "Auth");
    }

    public IActionResult Reestablecer()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> ReestablecerClave(VMUsuarioLogin modelo)
    {
        try
        {
            // ✅ CORREGIDO: Ahora incluye correo=[correo]&clave=[clave]
            string urlPlantillaCorreo =
                $"{Request.Scheme}://{Request.Host}/Correo/ReestablecerClave?correo=[correo]&clave=[clave]";

            bool result = await _usuarioService.ReestablecerClave(
                modelo.Correo!,
                urlPlantillaCorreo
            );

            if (result)
            {
                return Json(
                    new
                    {
                        success = true,
                        mensaje = "Tu contraseña ha sido restablecida exitosamente. Revisa tu correo electrónico para obtener tu nueva contraseña.",
                    }
                );
            }
            else
            {
                return Json(
                    new
                    {
                        success = false,
                        mensaje = "No se pudo restablecer la contraseña. Por favor verifica que el correo esté registrado.",
                    }
                );
            }
        }
        catch (Exception ex)
        {
            return Json(new { success = false, mensaje = "Error: " + ex.Message });
        }
    }
}
