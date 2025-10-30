using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioModificadoresAcceso
{
    internal class Libro
    {
        private string _titulo;
        private string _autor;
        private int _paginas;

        public Libro(string titulo, string autor, int paginas)
        {
            _titulo = titulo;
            _autor = autor;
            _paginas = paginas;
        }

        public void MostrarDatos()
        {
            Console.WriteLine("\n--- Información del libro ---");
            Console.WriteLine("Título: " + _titulo);
            Console.WriteLine("Autor: " + _autor);
            Console.WriteLine("Páginas: " + _paginas);
        }

        private void ActualizarPaginas()
        {
            Console.Write("Ingrese el nuevo número de páginas para " + _titulo + ": ");
            _paginas = int.Parse(Console.ReadLine());
        }

        protected string GenerarResumen()
        {
            return "Resumen: " + _titulo + " de " + _autor + " tiene " + _paginas + " páginas.";
        }

        public void ModificarPaginas()
        {
            ActualizarPaginas();
        }

        public void MostrarResumen()
        {
            Console.WriteLine(GenerarResumen());
        }
    }

    class LibroDigital : Libro
    {
        private double _tamanoArchivo;

        public LibroDigital(string titulo, string autor, int paginas, double tamanoArchivo)
            : base(titulo, autor, paginas)
        {
            _tamanoArchivo = tamanoArchivo;
        }

        public void MostrarResumenDigital()
        {
            Console.WriteLine(GenerarResumen() + " Tamaño del archivo: " + _tamanoArchivo + " MB.");
        }
    }
}