using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3Ejercicios2
{
    public class Program
    {
        static void Main(string[] args)
        {
            List<Empleado> empleados = new List<Empleado> {
            new Empleado { Nombre = "Juan", Departamento = "Ventas", Salario = 900 },
            new Empleado { Nombre = "María", Departamento = "Ventas", Salario = 1100 },
            new Empleado { Nombre = "Pedro", Departamento = "TI", Salario = 1800 },
            new Empleado { Nombre = "Lucía", Departamento = "TI", Salario = 2000 },
            new Empleado { Nombre = "Andrés", Departamento = "TI", Salario = 1700 },
            new Empleado { Nombre = "Sofía", Departamento = "RRHH", Salario = 1200}
            };
            var resultado = empleados
                .GroupBy(e => e.Departamento)
                .Select(depa => new {
                    Departamento = depa.Key,
                    Salario = depa.Count(),
                    Promedio = depa.Average(e => e.Salario)
                });

            foreach (var item in resultado)
            {
                Console.WriteLine($"Departamento: {item.Departamento} | Empleados: {item.Salario} | Salario Promedio: {item.Promedio:C2}");
            }

        }
    }
}
