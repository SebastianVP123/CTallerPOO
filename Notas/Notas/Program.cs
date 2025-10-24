using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notas
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Ingrese la primera nota:");
            float nota1 = float.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese la segunda nota:");
            float nota2 = float.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese la tercera nota:");
            float nota3 = float.Parse(Console.ReadLine());

            if (nota1 < 1.0f || nota1 > 5.0f || nota2 < 1.0f || nota2 > 5.0f || nota3 < 1.0f || nota3 > 5.0f)
            {

                Console.WriteLine("Error las notas deben estar entre 1 y 5");
                return;
            }
            else
            {
                float promedio = (nota1 + nota2 + nota3) / 3;
                Console.WriteLine("El promedio de las notas es: " + promedio);
                if (promedio >= 3.0f)
                {
                    Console.WriteLine("El estudiante aprobo");
                }
                else
                {
                    Console.WriteLine("El estudiante reprobo");
                }

            }

        }
    }
    }

