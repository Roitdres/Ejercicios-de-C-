using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio2U2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Vehiculo[] vehiculos = new Vehiculo[]
            {
            new Coche("Toyota", "Corolla", 2022, 4),
            new Motocicleta("Yamaha", "R15", 2023, "Deportivo"),
            new Coche("Chevrolet", "Spark", 2020, 5)
            };

            foreach (Vehiculo v in vehiculos)
            {
                v.MostrarDetalles();
                Console.WriteLine();
            }
        }
    }
}
