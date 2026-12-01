using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M2Ejercicio3
{
    public interface IComercio
    {
        void VenderProducto();
        decimal ObtenerPrecioProducto();
    }

    public class Tienda : IComercio
    {
        private string nombreProducto;
        private decimal precio;

        public Tienda(string nombreProducto, decimal precio)
        {
            this.nombreProducto = nombreProducto;
            this.precio = precio;
        }

        public void VenderProducto()
        {
            Console.WriteLine($"Producto vendido: {nombreProducto}");
        }

        public decimal ObtenerPrecioProducto()
        {
            return precio;
        }
    }
}
