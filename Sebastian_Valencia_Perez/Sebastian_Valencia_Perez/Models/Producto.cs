namespace Sebastian_Valencia_Perez.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public List<Venta>? Ventas { get; set; }
    }
}
