using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3Ejercicio2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            List<Empleado> empleados = new List<Empleado>
        {
            new Empleado { Nombre = "Juan", Departamento = "Ventas", Salario = 900m },
            new Empleado { Nombre = "María", Departamento = "Ventas", Salario = 1100m },
            new Empleado { Nombre = "Pedro", Departamento = "TI", Salario = 1800m },
            new Empleado { Nombre = "Lucía", Departamento = "TI", Salario = 2000m },
            new Empleado { Nombre = "Andrés", Departamento = "TI", Salario = 1700m },
            new Empleado { Nombre = "Sofía", Departamento = "RRHH", Salario = 1200m }
        };

            IEnumerable<IGrouping<string, Empleado>> grupos = empleados
                .GroupBy(e => e.Departamento);

            IEnumerable<string> resumen = grupos.Select(g =>
                $"Departamento: {g.Key} | Empleados: {g.Count()} | Salario promedio: {g.Average(e => e.Salario):C2}");

            resumen.ToList().ForEach(Console.WriteLine);
        }
    }
}
