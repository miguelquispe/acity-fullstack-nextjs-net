using GestionPedidos.Api.Domain.Entities;
using GestionPedidos.Api.Domain.Repositories;
using GestionPedidos.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GestionPedidos.Api.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly GestionPedidosDbContext _context;
        public UserRepository(GestionPedidosDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }
    }
}