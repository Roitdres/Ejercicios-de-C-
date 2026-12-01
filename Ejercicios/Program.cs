using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicios
{
   internal class Program
    {
        static void Main()
        {
            double? resultado = null;

            try
            {
                Console.Write("Ingrese el primer número: ");
                string entrada1 = Console.ReadLine();
                if (!double.TryParse(entrada1, out double num1))
                {
                    throw new FormatException("El primer valor ingresado no es un número válido.");
                }

                Console.Write("Ingrese el segundo número: ");
                string entrada2 = Console.ReadLine();
                if (!double.TryParse(entrada2, out double num2))
                {
                    throw new FormatException("El segundo valor ingresado no es un número válido.");
                }

                Console.Write("Seleccione una operación (+, -, *, /): ");
                string operacion = Console.ReadLine();

                switch (operacion)
                {
                    case "+":
                        resultado = num1 + num2;
                        break;

                    case "-":
                        resultado = num1 - num2;
                        break;

                    case "*":
                        resultado = num1 * num2;
                        break;

                    case "/":
                        if (num2 == 0)
                        {
                           
                            resultado = null;
                            throw new DivideByZeroException("No se puede dividir entre cero.");
                        }
                        resultado = num1 / num2;
                        break;

                    default:
                        throw new InvalidOperationException("Operación no válida.");
                }
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Error de entrada: {ex.Message}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Error matemático: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inesperado: {ex.Message}");
            }
            finally
            {
                if (resultado.HasValue)
                {
                    Console.WriteLine($"Resultado: {resultado.Value}");
                }
                else
                {
                    Console.WriteLine("No se pudo obtener un resultado (valor null).");
                }
            }
        }
    }
}
