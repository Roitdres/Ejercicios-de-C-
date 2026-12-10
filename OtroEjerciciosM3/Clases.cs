using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OtroEjerciciosM3
{
    public class Director
    
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Pais { get; set; }
    }

    public class Pelicula
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Genero { get; set; }
        public int AnioEstreno { get; set; }
        public int Duracion { get; set; }
        public double Calificacion { get; set; }
        public int IdDirector { get; set; }
    }
}
