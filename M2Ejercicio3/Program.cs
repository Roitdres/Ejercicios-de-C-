using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M2Ejercicio3
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Tienda tienda = new Tienda("Laptop", 850.50m);

            tienda.VenderProducto();
            Console.WriteLine($"Precio: {tienda.ObtenerPrecioProducto():C2}");
        }
    }
}
