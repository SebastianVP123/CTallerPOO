using System;

namespace POO
{
    public class Persona
    {
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public char Genero { get; set; } // 'F' o 'M'
        public string Telefono { get; set; }

        public Persona(string nombre, int edad, char genero, string telefono)
        {
            Nombre = nombre;
            Edad = edad;
            Genero = Char.ToUpper(genero);
            Telefono = telefono;
        }

        // Crea una nueva persona pidiendo los datos por consola
        public static Persona CrearDesdeEntrada()
        {
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            int edad;
            while (true)
            {
                Console.Write("Edad: ");
                string edadInput = Console.ReadLine();
                if (int.TryParse(edadInput, out edad) && edad >= 0)
                    break;
                Console.WriteLine("Edad inválida. Ingrese un número entero no negativo.");
            }

            char genero;
            while (true)
            {
                Console.Write("Género (F/M): ");
                string generoInput = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(generoInput))
                {
                    genero = Char.ToUpper(generoInput[0]);
                    if (genero == 'F' || genero == 'M') break;
                }
                Console.WriteLine("Género inválido. Ingrese 'F' o 'M'.");
            }

            Console.Write("Teléfono (opcional): ");
            string telefono = Console.ReadLine();

            return new Persona(nombre, edad, genero, telefono);
        }

        // Permite editar la información de la persona por consola
        public void EditarInformacion()
        {
            Console.WriteLine("--- Editar información ---");
            Console.Write($"Nombre ({Nombre}): ");
            string nombre = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(nombre)) Nombre = nombre;

            Console.Write($"Edad ({Edad}): ");
            string edadInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(edadInput) && int.TryParse(edadInput, out int edadNuevo) && edadNuevo >= 0)
                Edad = edadNuevo;

            Console.Write($"Género ({Genero}): ");
            string generoInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(generoInput))
            {
                char g = Char.ToUpper(generoInput[0]);
                if (g == 'F' || g == 'M') Genero = g;
                else Console.WriteLine("Entrada de género inválida. Se conserva el valor anterior.");
            }

            Console.Write($"Teléfono ({Telefono}): ");
            string telefono = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(telefono)) Telefono = telefono;

            Console.WriteLine("Información actualizada.");
        }

        public void ImprimirDetalles()
        {
            Console.WriteLine("--- Detalles de la persona ---");
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"Edad: {Edad}");
            Console.WriteLine($"Género: {Genero}");
            Console.WriteLine($"Teléfono: {Telefono}");
        }

        public int CalcularEdadEnDias()
        {
            // Aproximación simple: 1 año = 365 días
            return Edad * 365;
        }
    }
}
