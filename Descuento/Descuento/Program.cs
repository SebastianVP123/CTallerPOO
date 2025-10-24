using System;

namespace Descuento
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese el precio del producto: ");
            int precio = int.Parse(Console.ReadLine());

            if (precio > 100000)
            {
                float descuento = precio * 0.20f;
                float precioFinal = precio - descuento;
                Console.WriteLine($"El precio final con descuento es: {precioFinal}");
            }
            else
            {
                Console.WriteLine($"El precio final es: {precio}");
            }
        }
    }
}
