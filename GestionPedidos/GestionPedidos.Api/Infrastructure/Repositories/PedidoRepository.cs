using GestionPedidos.Api.Domain.Entities;
using GestionPedidos.Api.Domain.Repositories;
using GestionPedidos.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GestionPedidos.Api.Infrastructure.Repositories
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly GestionPedidosDbContext _context;

        public PedidoRepository(GestionPedidosDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Pedido>> GetAllAsync()
        {
            return await _context.Pedidos.ToListAsync();
        }

        public async Task<Pedido?> GetByIdAsync(int id)
        {
            return await _context.Pedidos.FindAsync(id);
        }

        public async Task<Pedido?> GetByNumeroPedidoAsync(string numeroPedido)
        {
            return await _context.Pedidos.FirstOrDefaultAsync(p => p.NumeroPedido == numeroPedido);
        }

        public async Task AddAsync(Pedido pedido)
        {
            await _context.Pedidos.AddAsync(pedido);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Pedido pedido)
        {
            _context.Pedidos.Update(pedido);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Pedido pedido)
        {
            _context.Pedidos.Remove(pedido);
            await _context.SaveChangesAsync();
        }
    }
}