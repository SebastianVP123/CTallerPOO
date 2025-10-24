using System;
using System.Collections.Generic;
using System.Linq;

namespace POO
{
    public class Biblioteca
    {
        private List<Libro> _libros = new List<Libro>();

        public void AgregarLibro(Libro libro)
        {
            _libros.Add(libro);
            Console.WriteLine("Libro agregado.");
        }

        public void ListarLibros()
        {
            if (_libros.Count == 0)
            {
                Console.WriteLine("No hay libros en la biblioteca.");
                return;
            }

            Console.WriteLine("--- Lista de libros ---");
            for (int i = 0; i < _libros.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_libros[i].Titulo} - {_libros[i].Autor}");
            }
        }

        public Libro BuscarPorTitulo(string titulo)
        {
            return _libros.FirstOrDefault(l => string.Equals(l.Titulo, titulo, StringComparison.OrdinalIgnoreCase));
        }
    }
}
