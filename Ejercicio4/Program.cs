using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio4
{

    public class Program
    {
        public static void Main(string[] args)
        {
            Random random = new Random();
            int numeroSecreto = random.Next(1, 101);
            int? intento = null;
            int intentos = 0;

            Console.WriteLine("Adivina el número entre 1 y 100.");

            while (intento != numeroSecreto)
            {
                Console.Write("Tu número: ");

                try
                {
                    intento = Convert.ToInt32(Console.ReadLine());
                }
                catch (Exception ex) when (ex is FormatException || ex is OverflowException)
                {
                    intento = null;
                    Console.WriteLine("Entrada inválida. Ingresa solo números.");
                    continue;
                }

                intentos++;

                if (intento < numeroSecreto)
                {
                    Console.WriteLine("El número es mayor.");
                }
                else if (intento > numeroSecreto)
                {
                    Console.WriteLine("El número es menor.");
                }
                else
                {
                    Console.WriteLine($"¡Correcto! Lo adivinaste en {intentos} intentos.");
                }
            }
        }
    }
}
