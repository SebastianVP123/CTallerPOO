using System;

namespace TransMovil
{
    class Vehiculo
    {
        public string _marca;
        public string _modelo;
        public double _kilometraje;
        public double _costoMantenimiento;

        public void MostrarInformacion()
        {
            Console.WriteLine("Marca: " + _marca);
            Console.WriteLine("Modelo: " + _modelo);
            Console.WriteLine("Kilometraje: " + _kilometraje);
            Console.WriteLine("Costo de mantenimiento: " + _costoMantenimiento);
        }
    }

    class Camion : Vehiculo
    {
        public double _capacidadCarga;

        public void MostrarCamion()
        {
            Console.WriteLine("Capacidad de carga: " + _capacidadCarga);
        }
    }
}