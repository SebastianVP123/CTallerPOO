namespace Sebastian_Valencia_Perez.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        public int Documento { get; set; }
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }
        public List<Venta>? Ventas { get; set; }

    }
}
