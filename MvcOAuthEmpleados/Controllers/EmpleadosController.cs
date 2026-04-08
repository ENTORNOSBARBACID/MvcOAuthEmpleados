using Microsoft.AspNetCore.Mvc;
using MvcOAuthEmpleados.Filters;
using MvcOAuthEmpleados.Models;
using MvcOAuthEmpleados.Services;
using System.Threading.Tasks;

namespace MvcOAuthEmpleados.Controllers
{
    public class EmpleadosController : Controller
    {
        private ServiceEmpleados service;
        public EmpleadosController(ServiceEmpleados service)
        {
            this.service = service;
        }
        [AuthorizeEmpleados]
        public async Task<IActionResult> Index()
        {
            List<Empleados> emp = await this.service.GetEmpleadosAsync();
            return View(emp);
        }
        [AuthorizeEmpleados]
        public async Task<IActionResult> Details(int id)
        {
            string token = HttpContext.Session.GetString("TOKEN");
            if(token == null)
            {
                ViewData["MENSAJE"] = "Debe hacer login";
                return View();
            }
            else
            {
                Empleados emp = await this.service.FindEmpleadosAsync(id, token);
                return View(emp);
            }
        }
    }
}
