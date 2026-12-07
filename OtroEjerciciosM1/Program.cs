using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace OtroEjerciciosM1
{
    internal class Program
    {
        static void Main(string[] args)
        {




            InicioSesion();
                
                

        }
        public class Movimeentos
        {
            public double ?depositar { get; set; }
            public double ?retirar { get; set; }
        }
        public static void Menu()
        {

            double Saldo = 1000;
            double saldo = 1000;
            double monto = 0;
            //double depositar = 0;
           //double retirar = 0;

           // int nummovimiento = 0;
            bool salir = false;
            var historial = new List<string>();
            Regex positivo = new Regex(@"^\d+$"); 
            Regex negativo = new Regex(@"^-\d+$");
            while (!salir)
            {


                Console.WriteLine("\n--- MENÚ ---");
                Console.WriteLine("Consultar Saldo");
                Console.WriteLine("Depositar");
                Console.WriteLine("Retirar");
             
                Console.WriteLine("Ver historial");
                Console.WriteLine("Salir");

                string entrada = Console.ReadLine();

                if (!int.TryParse(entrada, out int opcion))
                {
                    Console.WriteLine("Por favor, ingresa un número válido.");
                    continue;
                }

                

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine($"Su  Saldo es de {saldo}");
                        
                        break;
                    case 2:
                        Console.Write("Ingrese el monto a retirar: ");
                        if (!double.TryParse(Console.ReadLine(), out double montoDeposito) || montoDeposito <= 0)
                        {
                            Console.WriteLine("El valor ingresado no es válido. Debe ser un número mayor a cero.");
                        }

                        else
                        {
                            saldo += montoDeposito;
                            historial.Add($"Deposito {montoDeposito}");
                            Console.WriteLine($" Saldo actual: {saldo}");
                        }
                        break;
                    case 3:
                        Console.Write("Ingrese el monto a retirar: ");
                        if (!double.TryParse(Console.ReadLine(), out double montoRetiro) || montoRetiro <= 0)
                        {
                            Console.WriteLine("El valor ingresado no es válido. Debe ser un número mayor a cero.");
                        }
                        else if (montoRetiro > saldo)
                        {
                            Console.WriteLine($"Fondos insuficientes. Saldo disponible: {saldo}");
                        }
                        else
                        {
                            saldo -= montoRetiro;
                            historial.Add($"Deposito {montoRetiro}");
                            Console.WriteLine($" Saldo actual: {saldo}");
                        }
                        break;
                    case 4:
                        Console.WriteLine("\n--- HISTORIAL DE MOVIMIENTOS ---");
                        if (historial.Count == 0)
                        {
                            Console.WriteLine("Aún no hay movimientos registrados.");
                        }
                        else
                        {
                            for (int i = 0; i < historial.Count; i++)
                            {
                                Console.WriteLine($"{i + 1}. {historial[i]}");
                            }
                            Console.WriteLine($" Saldo actual: {saldo}");
                        }
                        break;

                    case 5:
                        salir = true;
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intenta de nuevo.");
                        break;
                }
            }
        }



        static void InicioSesion()
        {
            string pin = "1234";
            string entrada = "";
        
            for (int i =1; i <4; i++ ) { 
               Console.WriteLine("Ingrese el pin");
                entrada = Console.ReadLine();
                if (entrada.Length < 4 )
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
                Menu();
                    Console.WriteLine("Bievenido");
                    break;
                }
                Console.WriteLine($"Intentelo de a usado {i} intento de maximo de 3 ");
                if(i == 3)
                {
                    Console.WriteLine("Tarjeta bloqueda");
                }
            }

        }







    }
}
