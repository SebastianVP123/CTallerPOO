using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjerciciosPRIVATE_PUBLIC_PROTECTED
{
    internal class Animal
    {
        protected string _especie { get; set; }
        protected string _nombre { get; set; }
        public Animal(string especie, string nombre)
        {
            _especie = especie;
            _nombre = nombre;
        }
        protected void MostrarEspecie()//Metodo
        {
            Console.WriteLine($"Especie: {_especie}, Edad: {_nombre}");
        }
        //Herencia
        public class Perro : Animal
        {
            public Perro(string nombre) : base("Perro", nombre)
            {
            }
            public void MostrarInformacionPerro()
            {
                MostrarEspecie();//Accediendo al metodo protected desde la clase derivada
            }
        }
    }
}
