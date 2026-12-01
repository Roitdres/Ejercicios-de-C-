using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Ejercicio1U3
{
    public class Program
    {
        public static void Main(string[] args)
        {
            List<Producto> productos = new List<Producto>
        {
            new Producto { Nombre = "Laptop", Precio = 850.00m, Stock = 5 },
            new Producto { Nombre = "Mouse", Precio = 15.50m, Stock = 40 },
            new Producto { Nombre = "Teclado", Precio = 55.99m, Stock = 20 },
            new Producto { Nombre = "Monitor", Precio = 210.00m, Stock = 8 },
            new Producto { Nombre = "Cable USB", Precio = 5.00m, Stock = 100 },
            new Producto { Nombre = "Impresora", Precio = 120.75m, Stock = 3 }
        };

            IEnumerable<Producto> resultado = productos
                .Where(p => p.Precio > 50 && p.Stock > 10)
                .OrderByDescending(p => p.Precio);

            resultado.ToList().ForEach(p =>
                Console.WriteLine($"{p.Nombre} - Precio: {p.Precio:C2} - Stock: {p.Stock}"));
        }
    }
}
