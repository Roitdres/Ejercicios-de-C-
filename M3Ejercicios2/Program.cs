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
            new Empleado { Nombre = "Juan", Departamento = "Ventas", Salario = 900 ,Puesto ="Jefe de Departamento"},
            new Empleado { Nombre = "María", Departamento = "Ventas", Salario = 1100 ,Puesto = "Empleado"},
            new Empleado { Nombre = "Pedro", Departamento = "TI", Salario = 1800 ,Puesto="Jefe de Departamento"},
            new Empleado { Nombre = "Lucía", Departamento = "TI", Salario = 2000 ,Puesto="Tecnico"},
            new Empleado { Nombre = "Andrés", Departamento = "TI", Salario = 1700 ,Puesto="Tecnico"},
            new Empleado { Nombre = "Sofía", Departamento = "RRHH", Salario = 1200,Puesto="Empleada"}
            };
            var resultado = empleados
                .GroupBy(e => e.Departamento)
                .Select(depa => new
                {
                    Departamento = depa.Key,
                    Salario = depa.Count(),
                    Promedio = depa.Average(e => e.Salario),
                    max= depa.Max(e =>e.Salario)
                });
            var resultado2 = empleados

                .GroupBy(depa2 => new { depa2.Puesto, depa2.Departamento }

                )
                
                .Select(depa3 => new
                {
                    Puesto = depa3.Key.Puesto,
                    Salario = depa3.Sum(e => e.Salario)
                }
                                                           );


            foreach (var item in resultado)
            {
                Console.WriteLine($"Departamento: {item.Departamento} | Empleados: {item.Salario} | Salario Promedio: {item.Promedio:C2} |maximo {item.max:C2}");
            }
            Console.WriteLine("========================================================================================");
            foreach (var item in resultado2)
            {
                Console.WriteLine($"Puesto:{item.Puesto} |     Salario:{item.Salario:C2}");
                    
                    }
        }
    }
}
