using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioModificadoresAcceso
{
    internal class Empleado
    {
        public string _nombre;
        public string _cargo;
        public double _salario;

        public Empleado(string nombre, string cargo, double salario)
        {
            _nombre = nombre;
            _cargo = cargo;
            _salario = salario;
        }

        public void MostrarDatos()
        {
            Console.WriteLine("\n--- Datos del empleado ---");
            Console.WriteLine("Nombre: " + _nombre);
            Console.WriteLine("Cargo: " + _cargo);
            Console.WriteLine("Salario: " + _salario);
        }

        public void ModificarSalario()
        {
            Console.Write("Ingrese el nuevo salario para " + _nombre + ": ");
            _salario = double.Parse(Console.ReadLine());
        }

        protected double ConsultarSalario()
        {
            return _salario;
        }
    }

    class Gerente : Empleado
    {
        public Gerente(string nombre, string cargo, double salario) : base(nombre, cargo, salario)
        {
        }

        public void MostrarConBono(double bonoAdicional)
        {
            double salarioTotal = ConsultarSalario() + bonoAdicional;
            Console.WriteLine("\n--- Datos del gerente ---");
            Console.WriteLine("Nombre: " + _nombre);
            Console.WriteLine("Cargo: " + _cargo);
            Console.WriteLine("Salario base: " + _salario);
            Console.WriteLine("Bono adicional: " + bonoAdicional);
            Console.WriteLine("Salario total con bono: " + salarioTotal);
        }
    }
}
