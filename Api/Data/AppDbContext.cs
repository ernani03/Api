using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<PedidoDetalle> PedidosDetalle { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<Cliente>().ToTable("Clientes");
            modelBuilder.Entity<Producto>().ToTable("Productos");
            modelBuilder.Entity<Pedido>(entity =>
            {
                entity.ToTable("Pedidos");
                entity.HasKey(e => e.ID);
                entity.Property(e => e.IdCliente).HasColumnName("Id_Cliente");
                entity.Property(e => e.Total).HasColumnName("total");
            });
            modelBuilder.Entity<PedidoDetalle>(entity =>
            {
                entity.ToTable("Pedidos_detalle");
                entity.HasKey(e => e.ID);
                entity.Property(e => e.IdPedido).HasColumnName("id_pedido");
                entity.Property(e => e.IdProducto).HasColumnName("id_producto");
                entity.Property(e => e.Cantidad).HasColumnName("cant");
                entity.Property(e => e.Precio).HasColumnName("precio");
            });
        }
    }
}
