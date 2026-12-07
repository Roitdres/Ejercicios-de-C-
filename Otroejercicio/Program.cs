using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Otroejercicio
{
    internal class Program
    {



        static void Main(string[] args)
        {

            IEnumerable<> bo = Book
                .OrderByDescending(b => b.sales)
            .Take(3);


        }
    }
}
