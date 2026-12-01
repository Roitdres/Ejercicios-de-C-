using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M2Ejercicio1
{
    public class Persona
    {
        private string nombre;
        private int edad;
        private string direccion;

        public Persona(string nombre, int edad, string direccion)
        {
            this.nombre = nombre;
            this.edad = edad;
            this.direccion = direccion;
        }

       
        public Persona(string nombre, int edad) : this(nombre, edad, "Sin dirección") { }

        public Persona(string nombre) : this(nombre, 0, "Sin dirección") { }

        public void Saludar()
        {
            Console.WriteLine($"Hola, mi nombre es {nombre} y tengo {edad} años.");
        }
    }
}
