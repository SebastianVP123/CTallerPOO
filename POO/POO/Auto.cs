using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POO
{
    internal class Auto
    {
        public string _marca {get; set;}
        public string _modelo {get; set;}
        public int _anio {get; set;}

        public Auto(string marca, string modelo, int anio)
        {
            _marca = marca;
            _modelo = modelo;
            _anio = anio;
        }

        //crear metodos
        public void MostrarInfo()//metodo para mostrar la informacion del auto
        {
            Console.WriteLine($"La Marca es: {_marca}, El Modelo es: {_modelo}, El Año es: {_anio}");
        }
    }

}
