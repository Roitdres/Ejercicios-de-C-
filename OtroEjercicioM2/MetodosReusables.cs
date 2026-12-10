using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OtroEjercicioM2
{
    public class MetodosReusables
    {
        public static string PedirTextoNoVacio(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                string entrada = Console.ReadLine()?.Trim();

                if (!string.IsNullOrWhiteSpace(entrada))
                {
                    return entrada;
                }

                Console.WriteLine("Error: Este campo no puede estar vacío. Intenta de nuevo.");
            }
        }

        public static DateTime PedirFechaHora(string mensaje)
        {
            string formato = "dd/MM/yyyy HH:mm";

            while (true)
            {
                Console.Write(mensaje);
                string entrada = Console.ReadLine()?.Trim();

                if (DateTime.TryParseExact(entrada, formato, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fechaValida))
                {
                    return fechaValida;
                }

                Console.WriteLine($"Error: Formato inválido. Usa exactamente {formato} (ej. 05/12/2026 14:30).");
            }
        }

        public static TipoVehiculo PedirTipoVehiculo()
        {
            while (true)
            {
                Console.WriteLine("Seleccione el tipo de vehículo:");
                Console.WriteLine("1. Automóvil ($1.00/h)");
                Console.WriteLine("2. Motocicleta ($0.50/h)");
                Console.WriteLine("3. Carga ($2.50/h)");
                Console.Write("Opción: ");

                string opcion = Console.ReadLine()?.Trim();

                switch (opcion)
                {
                    case "1":
                        return TipoVehiculo.Automovil;
                    case "2":
                        return TipoVehiculo.Motocicleta;
                    case "3":
                        return TipoVehiculo.Carga;
                    default:
                        Console.WriteLine("Error: Opción no válida. Elige 1, 2 o 3.");
                        break;
                }
            }
        }

        public static string PedirPlaca(string mensaje, int longitud = 7)
        {
            while (true)
            {
                string placa = PedirTextoNoVacio(mensaje).ToUpper();

                if (placa.Length != longitud)
                {
                    Console.WriteLine($"Error: La placa debe tener exactamente {longitud} caracteres.");
                    continue;
                }

                if (!placa.All(char.IsLetterOrDigit))
                {
                    Console.WriteLine("Error: La placa solo puede contener letras y números.");
                    continue;
                }

                return placa;
            }
        }

        public static string PedirSoloLetras(string mensaje)
        {
            while (true)
            {
                string texto = PedirTextoNoVacio(mensaje);

                if (texto.All(c => char.IsLetter(c) || c == ' '))
                {
                    return texto;
                }

                Console.WriteLine("Error: Solo se permiten letras y espacios.");
            }
        }
    }
}
