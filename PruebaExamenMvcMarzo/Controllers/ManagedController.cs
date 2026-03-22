using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using PruebaExamenMvcMarzo.Models;
using PruebaExamenMvcMarzo.Repositories;
using System.Security.Claims;

namespace PruebaExamenMvcMarzo.Controllers
{
    public class ManagedController : Controller
    {
        RepositoryUsuarios repo;
        public ManagedController(RepositoryUsuarios repo)
        {
            this.repo = repo;
        }
        public async Task<IActionResult> Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(Usuario_cubos usu)
        {
            Usuario_cubos usuario = await this.repo.LogIn(usu.Nombre, usu.Contraseña);
            if (usuario != null)
            {
                ClaimsIdentity identity = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, usuario.Nombre),
                    new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString())
                }, CookieAuthenticationDefaults.AuthenticationScheme);
                ClaimsPrincipal userPrincipal =
                   new ClaimsPrincipal(identity);
                await HttpContext.SignInAsync
                        (CookieAuthenticationDefaults.AuthenticationScheme,
                        userPrincipal);
                return RedirectToAction("Index", "Home");

            }
            else
            {
                ViewData["MENSAJE"] = "Credenciales incorrectas";
                return View();
            }
        }
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync
                (CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }
    }
}
