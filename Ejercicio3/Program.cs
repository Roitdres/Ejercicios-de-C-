using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio3
{
    internal class Program
    {
        static void Main()
        {
            const double TASA_USD_EUR = 0.92;
            const double TASA_USD_MXN = 20.15;
            const double TASA_EUR_MXN = 21.90;

            string continuar;

            do
            {
                double? montoValido = null;

                try
                {
                    Console.WriteLine("\n--- CONVERSOR DE MONEDAS ---");
                    Console.WriteLine("Monedas disponibles: 1. USD | 2. EUR | 3. MXN");

                    Console.Write("Seleccione moneda de origen (1-3): ");
                    string origen = Console.ReadLine();

                    Console.Write("Seleccione moneda de destino (1-3): ");
                    string destino = Console.ReadLine();

                    Console.Write("Ingrese la cantidad a convertir: ");
                    if (!double.TryParse(Console.ReadLine(), out double cantidad) || cantidad < 0)
                    {
                        throw new FormatException("Cantidad no válida. Debe ser un número positivo.");
                    }

                    montoValido = cantidad;
                    double resultado = 0;

                    switch (origen + "-" + destino)
                    {
                        case "1-1":
                        case "2-2":
                        case "3-3":
                            resultado = montoValido.Value;
                            break;
                        case "1-2":
                            resultado = montoValido.Value * TASA_USD_EUR;
                            break;
                        case "2-1":
                            resultado = montoValido.Value / TASA_USD_EUR;
                            break;
                        case "1-3":
                            resultado = montoValido.Value * TASA_USD_MXN;
                            break;
                        case "3-1":
                            resultado = montoValido.Value / TASA_USD_MXN;
                            break;
                        case "2-3":
                            resultado = montoValido.Value * TASA_EUR_MXN;
                            break;
                        case "3-2":
                            resultado = montoValido.Value / TASA_EUR_MXN;
                            break;
                        default:
                            montoValido = null;
                            throw new InvalidOperationException("Selección de monedas no válida.");
                    }

                    Console.WriteLine($"Resultado de la conversión: {resultado:F2}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }

                if (!montoValido.HasValue)
                {
                    Console.WriteLine("No se pudo procesar la operación (monto null).");
                }

                Console.Write("\n¿Desea realizar otra conversión? (s/n): ");
                continuar = Console.ReadLine().ToLower();

            } while (continuar == "s");
        }
    }
}
