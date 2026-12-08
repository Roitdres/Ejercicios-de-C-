using OtroEjercicioM2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace OtroEjerciciosM2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var estacionamiento = new List<Ticket>();

            bool salir = false;
            while (!salir)
            {
                Console.WriteLine("\n--- MENÚ ---");
                Console.WriteLine("1.Registrar Ingreso");
                Console.WriteLine("2.Registrar Salida");
                Console.WriteLine("3.Consultar estado ");
                Console.WriteLine("4.Salir");
                string entrada = Console.ReadLine();

                if (!int.TryParse(entrada, out int opcion))
                {
                    Console.WriteLine("Por favor, ingresa un número válido.");
                    continue;

                }

                switch (opcion)
                {
                    case 1:
                        Metodos.RegistrarIngreso(estacionamiento);
                        break;
                    case 2:
                        Metodos.RegistrarSalida(estacionamiento);
                        break;
                    case 3:
                        Metodos.Consulta(estacionamiento);
                        break;
                    case 4:
                        Metodos.ResumenFinal(estacionamiento);
                        salir = true;
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intenta de nuevo.");
                        break;

                }



            }



        }
        //la placas de auto y carga son 7 caracteres y la de moto 6 

    }

}