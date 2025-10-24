using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace EstructuraDeControl
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Ingrese un numero:");

            //int numero = int.Parse(Console.ReadLine()); /*readline es para leer la entrada del usuario por consola*/
            //if (numero % 2 == 0) /*si el numero es par*/
            //{
            //    Console.WriteLine("El numero que usted ingreso es: " + numero + " Es Par");
            //}
            //else /*si no es par, es impar*/
            //{
            //    Console.WriteLine($"El numero que usted ingreso {numero} es impar " );
            //}

            //Console.WriteLine("Ingrese la primera nota:");
            //float nota1 = float.Parse(Console.ReadLine());
            //Console.WriteLine("Ingrese la segunda nota:");
            //float nota2 = float.Parse(Console.ReadLine());
            //Console.WriteLine("Ingrese la tercera nota:");
            //float nota3 = float.Parse(Console.ReadLine());

            //if (nota1 < 1.0f || nota1 > 5.0f || nota2 < 1.0f || nota2 > 5.0f || nota3 < 1.0f || nota3 > 5.0f)
            //{

            //    Console.WriteLine("Error las notas deben estar entre 1 y 5");
            //    return;
            //}
            //else
            //{
            //    float promedio = (nota1 + nota2 + nota3) / 3;
            //    Console.WriteLine("El promedio de las notas es: " + promedio);
            //    if (promedio >= 3.0f)
            //    {
            //        Console.WriteLine("El estudiante aprobo");
            //    }
            //    else
            //    {
            //        Console.WriteLine("El estudiante reprobo");
            //    }

            //}

            //Taller

            Ejercicio 1


                const float interes = 0.05f;
            const int anios = 5;

            Console.Write("Ingrese el monto del préstamo: ");
            float prestamo = float.Parse(Console.ReadLine());

            float interesAnual = prestamo * interes;
            float interesTrimestre = interesAnual / 4;
            float interesMes = interesAnual / 12;
            float totalIntereses = interesAnual * anios;
            float totalPagar = prestamo + totalIntereses;

            Console.WriteLine("\n--- RESULTADOS ---");
            Console.WriteLine("Intereses pagados en un año: " + interesAnual);
            Console.WriteLine("Intereses pagados en el tercer trimestre del año: " + interesTrimestre);
            Console.WriteLine("Intereses pagados en el primer mes: " + interesMes);
            Console.WriteLine("Total de intereses pagados en 5 años: " + totalIntereses);
            Console.WriteLine("Total a pagar (capital + intereses): " + totalPagar);

            Console.ReadKey();

            Ejercicio 2

            float EPS = 0.125f;
            float Pensiones = 0.16f;

            Console.WriteLine("Ingrese el salario mensual del empleado: ");
            float salario = float.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese el valor del ahorro mensual programado: ");
            float ahorroMensual = float.Parse(Console.ReadLine());

            float DescuentoSalud = salario * EPS;
            float DescuentoPension = salario * Pensiones;
            float totalDescuentos = DescuentoSalud + DescuentoPension + ahorroMensual;
            float totalRecibir = salario - totalDescuentos;


            Console.WriteLine("/n Colilla de pago");
            Console.WriteLine("Salario del empleado: " + salario);
            Console.WriteLine("Ahorro mensual: " + ahorroMensual);
            Console.WriteLine("Descuento por salud: " + DescuentoSalud);
            Console.WriteLine("Descuento por pension: " + DescuentoPension);
            Console.WriteLine("Total a recibir: " + totalRecibir);

            Console.ReadKey();

            //Ejercicio 3



        }
        }



    }



