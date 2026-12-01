using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio2
{
    internal class Program
    {
        static void Main()
        {
            double? calificacion = null;

            try
            {
                Console.Write("Ingrese la calificación del estudiante (0 a 100): ");
                string entrada = Console.ReadLine();

                if (!double.TryParse(entrada, out double nota))
                {
                    throw new FormatException("El valor ingresado no es un número válido.");
                }

                if (nota < 0 || nota > 100)
                {
                    throw new ArgumentOutOfRangeException("La calificación debe estar entre 0 y 100.");
                }

                calificacion = nota;
                int rango = (int)calificacion.Value / 10;
                string estado;

                switch (rango)
                {
                    case 10:
                    case 9:
                        estado = "Aprobado";
                        break;
                    case 8:
                    case 7:
                    case 6:
                        estado = "Necesita mejorar";
                        break;
                    default:
                        estado = "Reprobado";
                        break;
                }

                Console.WriteLine($"Calificación: {calificacion.Value} -> Estado: {estado}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                if (!calificacion.HasValue)
                {
                    Console.WriteLine("No se registró ninguna calificación válida (null).");
                }
            }
        }
    }
}
