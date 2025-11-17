using Sebastian_Valencia_Perez.Models;
using Microsoft.EntityFrameworkCore;


namespace Sebastian_Valencia_Perez.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Producto> Productos { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<Cliente> Clientes { get; set; }


    }
}
