using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
//using System.OtroEjerciciosM1.Program;
using OtroEjerciciosM1;

namespace OtroEjerciciosM1
{
    public class Metodos
    {
       public  static void InicioSesion()
        {
            string pin = "1234";
            string entrada = "";

            for (int i = 1; i < 4; i++)
            {
                Console.WriteLine("Ingrese el pin");
                entrada = Console.ReadLine();
                if (entrada.Length < 4)
                {
                    Console.WriteLine("El PIN debe ser igual  a 4");

                }
                Regex regex = new Regex(@"^\d+$");
                if (regex.Match(entrada).Value == "")
                {
                    Console.WriteLine("El PIN solo debe ser numeros no letras ni signos");


                }
                if (pin == entrada)
                {
                    Program.Menu();
                    Console.WriteLine("Bievenido");
                    break;
                }
                Console.WriteLine($"Intentelo de a usado {i} intento de maximo de 3 ");
                if (i == 3)
                {
                    Console.WriteLine("Tarjeta bloqueda");
                }
            }

        }
    }
}
