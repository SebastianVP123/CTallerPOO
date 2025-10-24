using System;
using System.Collections.Generic;

namespace POO
{
    internal class Producto
    {
        public int _id { get; set; }
        public string _nombre { get; set; }
        public decimal _precio { get; set; }

        public Producto(int id, string nombre, decimal precio)
        {
            _id = id;
            _nombre = nombre;
            _precio = precio;
        }
    }

    internal class ProductoCRUD
    {
        public List<Producto> productos = new List<Producto>(); // Lista de productos
        public int siguienteId = 1; // Se agrega el primer producto

        public void CrearProducto()
        {
            Console.WriteLine("Ingrese el nombre del producto: ");
            string nombre = Console.ReadLine();
            Console.WriteLine("Ingrese el precio del producto: ");
            decimal precio = decimal.Parse(Console.ReadLine());

            Producto nuevoProducto = new Producto(siguienteId++, nombre, precio);
            productos.Add(nuevoProducto);
        }

        public void LeerProductos()
        {
            foreach (var producto in productos)
            {
                Console.WriteLine($"ID: {producto._id}, Nombre: {producto._nombre}, Precio: {producto._precio}");
            }
        }

        public void ActualizarProducto()
        {
            Console.WriteLine("Ingrese el ID del producto a actualizar: ");
            int id = int.Parse(Console.ReadLine());
            Producto producto = productos.Find(p => p._id == id);

            if (producto != null)
            {
                Console.WriteLine("Ingrese el nuevo nombre del producto: ");
                string nuevoNombre = Console.ReadLine();
                Console.WriteLine("Ingrese el nuevo precio del producto: ");
                decimal nuevoPrecio = decimal.Parse(Console.ReadLine());

                producto._nombre = nuevoNombre;
                producto._precio = nuevoPrecio;
                Console.WriteLine("Producto actualizado exitosamente.");
            }
            else
            {
                Console.WriteLine("Producto no encontrado.");
            }
        }
    }
}
