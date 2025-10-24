using System;

namespace POO
{
    public class Libro
    {
        public string Titulo { get; }
        public string Autor { get; }
        public string Editorial { get; }
        public int AnioPublicacion { get; }

        public Libro(string titulo, string autor, string editorial, int anioPublicacion)
        {
            Titulo = titulo;
            Autor = autor;
            Editorial = editorial;
            AnioPublicacion = anioPublicacion;
        }

        public void ImprimirDetalles()
        {
            Console.WriteLine("--- Libro ---");
            Console.WriteLine($"Título: {Titulo}");
            Console.WriteLine($"Autor: {Autor}");
            Console.WriteLine($"Editorial: {Editorial}");
            Console.WriteLine($"Año de publicación: {AnioPublicacion}");
        }
    }
}
