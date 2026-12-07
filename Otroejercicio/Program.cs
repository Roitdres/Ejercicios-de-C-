using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace OtroEjercicio
{
    internal class Program
    {

        static void Mostrar<T>(string titulo, IEnumerable<T> coleccion, Func<T, string> formato)
        {
            Console.WriteLine($"\n--- {titulo} ---");

            foreach (var item in coleccion)
            {
  
                Console.WriteLine(formato(item));
            }
        }
        static void Main(string[] args)
        {
   

            var top3Mas = Book.Books()
                .OrderByDescending(x => x.Sales)
                .Take(3);


            Console.WriteLine("Los 3 libros con más ventas son:\n");
            Mostrar("Top 3 libros más vendidos", top3Mas, b => $"- {b.Title} ({b.Sales} millones)");

            foreach (var libro in top3Mas)
            {
                Console.WriteLine($"- {libro.Title} ({libro.Sales} millones de ventas)");
            }


            var top3Menos = Book.Books()
                .OrderBy(x => x.Sales)
                .Take(3);
            Console.WriteLine("Los 3 libros con más ventas son:\n");
            Mostrar("Top 3 libros más vendidos", top3Menos, b => $"- {b.Title} ({b.Sales} millones)");
            foreach (var libro in top3Menos)
            {
                Console.WriteLine($"- {libro.Title} ({libro.Sales} millones de ventas)");
            }
        }
    }
}
