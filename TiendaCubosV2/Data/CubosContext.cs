using Microsoft.EntityFrameworkCore;
using TiendaCubosV2.Models;

namespace TiendaCubosV2.Data
{
    public class CubosContext:DbContext
    {
        public CubosContext(DbContextOptions<CubosContext> options):base(options)  { }
        public DbSet<Cubo> Cubos { get; set; }
        public DbSet<Compra> Compras { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Le decimos a EF que la clave de Compra son esas dos columnas juntas
            modelBuilder.Entity<Compra>()
                .HasKey(c => new { c.IdCompra, c.IdCubo });

            base.OnModelCreating(modelBuilder);
        }
    }
}
