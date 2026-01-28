using GestionPedidos.Api.Domain.Entities;
using GestionPedidos.Api.Infrastructure.Persistence;

namespace GestionPedidos.Api.Infrastructure.Persistence
{
    public static class DbInitializer
    {
        public static void Seed(GestionPedidosDbContext context)
        {
            if (!context.Users.Any())
            {
                context.Users.AddRange(
                    new User
                    {
                        Email = "mq@acity.com",
                        PasswordHash = "admin123", // En producción, usar hash seguro
                        Role = "Admin"
                    },
                    new User
                    {
                        Email = "user@acity.com",
                        PasswordHash = "user123", // En producción, usar hash seguro
                        Role = "User"
                    }
                );
                context.SaveChanges();
            }
        }
    }
}