using GestionPedidos.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestionPedidos.Api.Infrastructure.Persistence
{
    public class GestionPedidosDbContext : DbContext
    {
        public GestionPedidosDbContext(DbContextOptions<GestionPedidosDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Índice único para NumeroPedido
            modelBuilder.Entity<Pedido>()
                .HasIndex(p => p.NumeroPedido)
                .IsUnique();
        }
    }
}
