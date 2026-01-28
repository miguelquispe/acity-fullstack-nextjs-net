using GestionPedidos.Api.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GestionPedidos.Api.Domain.Repositories
{
    public interface IPedidoRepository
    {
        Task<IEnumerable<Pedido>> GetAllAsync();
        Task<Pedido?> GetByIdAsync(int id);
        Task<Pedido?> GetByNumeroPedidoAsync(string numeroPedido);
        Task AddAsync(Pedido pedido);
        Task UpdateAsync(Pedido pedido);
        Task DeleteAsync(Pedido pedido);
    }
}