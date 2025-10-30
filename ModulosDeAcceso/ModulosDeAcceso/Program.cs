using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjerciciosPRIVATE_PUBLIC_PROTECTED
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //-------------------------------METODO PRIVATE--------------------------------
            //Persona persona1 = new Persona("Juan", 30);
            //persona1._nombre = "Pedro";
            ////persona1.MostrarInformacion(); No se puede acceder al metodo porque es privado
            //persona1.accederMetodoPrivado();
            //-------------------------------METODO PROTECTED--------------------------------
            //Animal.Perro animal1 = new Animal.Perro("Perro");
            //animal1.MostrarEspecie(); No se puede acceder al metodo porque es protected
            /*animal1.MostrarInformacionPerro();*///Si se puede acceder al metodo porque es publico

            //-------------------------------Ejercicios--------------------------------

            // Crear dos 
            var m1 = new Mascota { Nombre = "Firulais", Edad =3, Tipo = "Perro", Peso =12.5 };
            var m2 = new Mascota { Nombre = "Misu", Edad =2, Tipo = "Gato", Peso =4.2 };

            // Mostrar información
            m1.MostrarInformacion();
            Console.WriteLine($"Edad en años humanos: {m1.CalcularEdadHumana()}");

            m2.MostrarInformacion();
            Console.WriteLine($"Edad en años humanos: {m2.CalcularEdadHumana()}");

            Console.WriteLine("Presione una tecla para salir...");
            Console.ReadKey();


        }


    }
}
