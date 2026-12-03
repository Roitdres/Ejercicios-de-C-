using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3Ejercicio3
{
    public class Program
    {
        static void Mostrar(string titulo, IEnumerable<Cliente> clientes)
        {
            Console.WriteLine($"\n--- {titulo} ---");
         
            foreach (var item in clientes)
            {
                Console.WriteLine($"Clientes: {item.Nombre}  ");
            }
        }
        static void Main(string[] args)
        {
            List<Cliente> clientesActivos = new List<Cliente>
           {
            new Cliente { Id = 1, Nombre = "Marcos", Ciudad = "Quito", Saldo = 7500 },
            new Cliente { Id = 2, Nombre = "Ana", Ciudad = "Guayaquil", Saldo = 3200 },
            new Cliente { Id = 3, Nombre = "María", Ciudad = "Quito", Saldo = 12000 },
            new Cliente { Id = 4, Nombre = "Luis", Ciudad = "Cuenca", Saldo = 4800 }
           };

            List<Cliente> clientesInactivos = new List<Cliente>
            {
            new Cliente { Id = 3, Nombre = "María", Ciudad = "Quito", Saldo = 12000 },
            new Cliente { Id = 5, Nombre = "Miguel", Ciudad = "Guayaquil", Saldo = 9000 },
            new Cliente { Id = 6, Nombre = "Sofía", Ciudad = "Quito", Saldo = 1500 },
            new Cliente { Id = 1, Nombre = "Marcos", Ciudad = "Quito", Saldo = 7500 }
            };
            List<Cliente> todosLosClientes = clientesActivos.Concat(clientesInactivos).ToList();

            var NoDuplicados = todosLosClientes
                .GroupBy(c => c.Id)
                .Select(g => g.First())
                .ToList();
            Mostrar("Todos los clientes (con duplicados)", todosLosClientes);
            Mostrar("Clientes sin duplicados", NoDuplicados);

            var Mayor5000 = NoDuplicados.Where(e => e.Saldo > 5000);
            var ClientesQuito = NoDuplicados.Where(c => c.Ciudad == "Quito");
            var ClientesconM= NoDuplicados.Where(c => c.Nombre.StartsWith("M"));

            Mostrar("Saldo mayor a 5000", Mayor5000);
            Mostrar("Clientes de Quito", ClientesQuito);
            Mostrar("Nombres que empiezan con M", ClientesconM);
            
            int cantidad = NoDuplicados.Count();
            decimal SaldoTotal = NoDuplicados.Sum(e => e.Saldo);
            decimal SaldoPromedio = NoDuplicados.Average(e => e.Saldo);
            Cliente MayorSaldo = NoDuplicados.OrderByDescending(e => e.Saldo).First();
            Cliente MenorSaldo = NoDuplicados.OrderBy(e => e.Saldo).First();

            Console.WriteLine($"Cantidad total: {cantidad}");
            Console.WriteLine($"Saldo total acumulado: {SaldoTotal:C2}");
            Console.WriteLine($"Saldo promedio: {SaldoPromedio:C2}");
            Console.WriteLine($"Mayor saldo: {MayorSaldo.Nombre} ({MayorSaldo.Saldo:C2})");
            Console.WriteLine($"Menor saldo: {MenorSaldo.Nombre} ({MenorSaldo.Saldo:C2})");

            var top3 = NoDuplicados
               .OrderByDescending(c => c.Saldo)
                .Take(3);
                

          
            Console.WriteLine("===================================Top 3 clientes con mayor saldo==================================");
            foreach (var top in top3)
            {
                Console.WriteLine($"Clientes:{top.Nombre} |     Saldo:{top.Saldo:C2}");

            }
            //Mostrar("Top 3 clientes con mayor saldo", top3);

        }
      
    }
}
