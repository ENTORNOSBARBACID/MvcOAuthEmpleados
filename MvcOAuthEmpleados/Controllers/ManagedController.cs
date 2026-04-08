using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using MvcOAuthEmpleados.Filters;
using MvcOAuthEmpleados.Models;
using MvcOAuthEmpleados.Services;
using System.Security.Claims;

namespace MvcOAuthEmpleados.Controllers
{
    public class ManagedController : Controller
    {
        private ServiceEmpleados service;
        public ManagedController(ServiceEmpleados service)
        {
            this.service = service;
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<ActionResult> Login(LoginModel login)
        {
            string token = await this.service.GetTokenAsync(login.UserName, login.Password);
            if(token == null)
            {
                ViewData["MENSAJE"] = "Creedenciales incorrectas";
            }
            else
            {
                HttpContext.Session.SetString("TOKEN", token);
                ClaimsIdentity identity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme,
                    ClaimTypes.Name, ClaimTypes.Role);
                //ALMACENAMOS EL NOMBRE DE USUARIO 
                identity.AddClaim(new Claim(ClaimTypes.Name, login.UserName));
                //ALMACENAMOS EL PASSWORD DEL USUARIO OMO IDENTIFIER
                identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, login.Password));
                identity.AddClaim(new Claim("TOKEN", token));
                //DAMOS DE ALTA AL USUARIO DURANTE 20 MINUTOS
                ClaimsPrincipal principal = new ClaimsPrincipal(identity);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal,
                new AuthenticationProperties
                {
                    ExpiresUtc = DateTime.UtcNow.AddMinutes(20)
                });
                return RedirectToAction("Index", "Home");
            }
            return View();
        }
        public async Task<ActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }
        [AuthorizeEmpleados]
        public async Task<ActionResult> PerfilEmpleado()
        {
            Empleados empleado = await this.service.VerPerfil();
            return View(empleado);
        }
        
    }
}
