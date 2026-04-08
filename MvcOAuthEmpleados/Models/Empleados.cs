using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace MvcOAuthEmpleados.Models
{
    public class Empleados
    {
        public int IdEmpleado { get; set; }
        public string Apellido { get; set; }
        public string Oficio { get; set; }
        public int Salario { get; set; }
        public int IdDepartamento { get; set; }
    }
}
