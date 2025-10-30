using System;

namespace EjerciciosPRIVATE_PUBLIC_PROTECTED
{
    internal class Mascota
    {
        // Propiedades 
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public string Tipo { get; set; }
        public double Peso { get; set; }

        // Mostrar información completa en consola
        public void MostrarInformacion()
        {
            Console.WriteLine("--- Datos de la mascota ---");
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"Edad: {Edad}");
            Console.WriteLine($"Tipo: {Tipo}");
            Console.WriteLine($"Peso: {Peso}");
        }

        // Calcular edad en años humanos 
        public int CalcularEdadHumana()
        {
            switch (Tipo)
            {
                case "Perro":
                case "perro":
                    return Edad * 7;
                case "Gato":
                case "gato":
                    return Edad * 6;
                default:
                    return Edad;
            }
        }
    }
}
