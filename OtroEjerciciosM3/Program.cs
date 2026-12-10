using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OtroEjerciciosM3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Director> directores = new List<Director>
            {
                new Director { Id = 1, Nombre = "Christopher Nolan", Pais = "Reino Unido" },    
                new Director { Id = 2, Nombre = "Denis Villeneuve", Pais = "Canadá" },          
                new Director { Id = 3, Nombre = "Bong Joon-ho", Pais = "Corea del Sur" },        
                new Director { Id = 4, Nombre = "Hayao Miyazaki", Pais = "Japón" },              
                new Director { Id = 5, Nombre = "Alfonso Cuarón", Pais = "México" }              
            };

            List<Pelicula> peliculas = new List<Pelicula>
            {
               
                new Pelicula { Id = 1, Titulo = "Inception", Genero = "Ciencia Ficción", AnioEstreno = 2010, Duracion = 148, Calificacion = 8.8, IdDirector = 1 },
                new Pelicula { Id = 2, Titulo = "Interstellar", Genero = "Ciencia Ficción", AnioEstreno = 2014, Duracion = 169, Calificacion = 8.7, IdDirector = 1 },
                new Pelicula { Id = 3, Titulo = "Oppenheimer", Genero = "Drama", AnioEstreno = 2023, Duracion = 180, Calificacion = 8.4, IdDirector = 1 },
                new Pelicula { Id = 4, Titulo = "Arrival", Genero = "Ciencia Ficción", AnioEstreno = 2016, Duracion = 116, Calificacion = 7.9, IdDirector = 2 },
                new Pelicula { Id = 5, Titulo = "Dune: Parte Dos", Genero = "Ciencia Ficción", AnioEstreno = 2024, Duracion = 166, Calificacion = 8.6, IdDirector = 2 },
                new Pelicula { Id = 6, Titulo = "Parásitos", Genero = "Suspenso", AnioEstreno = 2019, Duracion = 132, Calificacion = 8.5, IdDirector = 3 },
                new Pelicula { Id = 7, Titulo = "Memories of Murder", Genero = "Suspenso", AnioEstreno = 2003, Duracion = 131, Calificacion = 8.1, IdDirector = 3 },
                new Pelicula { Id = 8, Titulo = "El viaje de Chihiro", Genero = "Animación", AnioEstreno = 2001, Duracion = 125, Calificacion = 8.6, IdDirector = 4 },
                new Pelicula { Id = 9, Titulo = "The Prestige", Genero = "Suspenso", AnioEstreno = 2006, Duracion = 130, Calificacion = 8.5, IdDirector = 1 },
                new Pelicula { Id = 10, Titulo = "Blade Runner 2049", Genero = "Ciencia Ficción", AnioEstreno = 2017, Duracion = 164, Calificacion = 8.0, IdDirector = 2 },
                new Pelicula { Id = 11, Titulo = "El niño y la garza", Genero = "Animación", AnioEstreno = 2023, Duracion = 124, Calificacion = 7.4, IdDirector = 4 },
                new Pelicula { Id = 12, Titulo = "Tenet", Genero = "Acción", AnioEstreno = 2020, Duracion = 150, Calificacion = 7.3, IdDirector = 1 }
            };
          


                List<string> consulta1 = peliculas
                    .Where(p => p.AnioEstreno > 2010 && p.Calificacion > 7.5)
                    .Select(p => $"{p.Titulo} ({p.AnioEstreno})")
                    .ToList();
                
            Console.WriteLine("=== 1. Películas > 2010 con calificación > 7.5 ===");
            consulta1.ForEach(item => Console.WriteLine(item));

            List<string> consulta2 = peliculas
                    .Select(p => p.Genero)
                    .Distinct()
                    .ToList();

            Console.WriteLine("\n=== 2. Géneros sin repetir ===");
            consulta2.ForEach(genero => Console.WriteLine(genero));

            List<Pelicula> consulta3 = peliculas
                            .OrderByDescending(c => c.Calificacion)
                            .ThenBy(p => p.AnioEstreno)
                                    .ToList();
            Console.WriteLine("\n=== 3. De la mejor a peor segun la calificacion ===");
            consulta3.ForEach(p => Console.WriteLine($"{p.Titulo} ({p.AnioEstreno}) - Calificación: {p.Calificacion}"));


            List<Pelicula> consulta4 = peliculas
                     .OrderByDescending(c => c.Calificacion)
                     .Take(5)
                     .ToList();
            Console.WriteLine("\n=== 4. Las mejores 5 peliculas segun la calificacion ===");
            consulta4.ForEach(p => Console.WriteLine($"{p.Titulo} - Calificación: {p.Calificacion}"));
        

            // int pagina = 1;
            List<Pelicula> consulta5 = peliculas
                .OrderBy(p =>p.Id)
                     .Skip(0 * 4)
                     .Take(4)
                     .ToList();
           

            Console.WriteLine("\n=== 5. Peliculas paginadas ===");
            consulta5.ForEach(p => Console.WriteLine($"{p.Id}. {p.Titulo} ({p.Genero})"));


            Pelicula consulta6 = peliculas
                .Where(p => p.Duracion > 150)
                 .OrderBy(p => p.AnioEstreno)
                 .FirstOrDefault();
            if (consulta6 != null)
            {
                Console.WriteLine("\n=== 6. Pelicula mas antigua ===");
                Console.WriteLine($"{consulta6.Titulo} ({consulta6.AnioEstreno}) - {consulta6.Duracion} min");
            }
            else
            {
                Console.WriteLine("Ninguna película dura más de 150 minutos.");
            }

            List<string> consulta7 = peliculas
                .Join(directores ,
                 peli => peli.IdDirector,
                 direc => direc.Id,
                 (peli, direc) => $"{peli.Titulo} - {direc.Nombre} ({direc.Pais})")
               .ToList();
            Console.WriteLine("\n=== 7. Pelicula por TITULO DIRECTOR Y PAIS ===");
            consulta7.ForEach(p => Console.WriteLine(p));

            List<(string Nombre, int Cantidad, double Promedio)> consulta8 = directores
                .GroupJoin(peliculas,
                       direc => direc.Id,
                       peli => peli.IdDirector,
                       (direc, pelis) => (
                       Nombre: direc.Nombre,
                       Cantidad: pelis.Count(),
                       Promedio: pelis.Any() ? pelis.Average(p => p.Calificacion) : 0.0
                   ))
                    .Where(d => d.Cantidad > 0)
                    .ToList();
            Console.WriteLine("\n=== 8. Pelicula por director ===");
            consulta8.ForEach(x =>
              Console.WriteLine($"{x.Nombre}: {x.Cantidad} películas, promedio {x.Promedio:F2}"));

            List<string> consulta9 = directores
                  .GroupJoin(peliculas,
                       direc => direc.Id,
                       peli => peli.IdDirector,
                       (direc, pelis) => (
                       Nombre: direc.Nombre,
                       Cantidad: pelis.Count()


                   ))
                  .Where(d => d.Cantidad == 0)
                  .Select(d => $"{d.Nombre}")
                  .ToList();
            Console.WriteLine("\n=== 9.Director sin pelicula ===");
            consulta9.ForEach(x => Console.WriteLine($"Director sin películas: {x}"));
        }
    }
}
