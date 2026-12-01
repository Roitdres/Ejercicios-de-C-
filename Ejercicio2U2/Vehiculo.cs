using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio2U2
{
    public abstract class Vehiculo
    {
        protected string Marca { get; set; }
        protected string Modelo { get; set; }
        protected int Anio { get; set; }

        public Vehiculo(string marca, string modelo, int anio)
        {
            Marca = marca;
            Modelo = modelo;
            Anio = anio;
        }

        public virtual void MostrarDetalles()
        {
            Console.WriteLine($"Marca: {Marca}, Modelo: {Modelo}, Año: {Anio}");
        }
    }

    public class Coche : Vehiculo
    {
        private int NumeroDePuertas { get; set; }

        public Coche(string marca, string modelo, int anio, int numeroDePuertas)
            : base(marca, modelo, anio)
        {
            NumeroDePuertas = numeroDePuertas;
        }

        public override void MostrarDetalles()
        {
            base.MostrarDetalles();
            Console.WriteLine($"Número de puertas: {NumeroDePuertas}");
        }
    }
    public class Motocicleta : Vehiculo
    {
        private string TipoDeManillar { get; set; }

        public Motocicleta(string marca, string modelo, int anio, string tipoDeManillar)
            : base(marca, modelo, anio)
        {
            TipoDeManillar = tipoDeManillar;
        }

        public override void MostrarDetalles()
        {
            base.MostrarDetalles();
            Console.WriteLine($"Tipo de manillar: {TipoDeManillar}");
        }
    }
}
