using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using MvcOAuthEmpleados.Filters;
using MvcOAuthEmpleados.Models;
using MvcOAuthEmpleados.Services;
using System.Security.Claims;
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
        public async Task<IActionResult> Index()
        {
            List<Empleados> emp = await this.service.GetEmpleadosAsync();
            return View(emp);
        }
        [AuthorizeEmpleados]
        public async Task<IActionResult> Details(int id)
        {
                Empleados emp = await this.service.FindEmpleadosAsync(id);
                return View(emp);
        }
        [AuthorizeEmpleados]
        public async Task<IActionResult> VerCompañeros()
        {
            List<Empleados> empleado = await this.service.GetEmpleadosDepartamentosAsync();
            return View(empleado);
        }

    }
}
