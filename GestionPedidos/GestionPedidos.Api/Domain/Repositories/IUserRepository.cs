using GestionPedidos.Api.Domain.Entities;
using System.Threading.Tasks;

namespace GestionPedidos.Api.Domain.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task AddAsync(User user);
        // Otros métodos según necesidad
    }
}