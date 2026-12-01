using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M2Ejercicio1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Persona p1 = new Persona("Carlos", 25, "Av. 9 de Octubre");
            Persona p2 = new Persona("Ana", 30);
            Persona p3 = new Persona("Luis");

            p1.Saludar();
            p2.Saludar();
            p3.Saludar();
        }
    }
}
