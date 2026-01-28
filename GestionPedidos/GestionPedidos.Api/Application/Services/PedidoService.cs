using GestionPedidos.Api.Application.DTOs;
using GestionPedidos.Api.Application.Interfaces;
using GestionPedidos.Api.Domain.Entities;
using GestionPedidos.Api.Domain.Repositories;

namespace GestionPedidos.Api.Application.Services
{
    public class PedidoService : IPedidoService
    {
        private readonly IPedidoRepository _pedidoRepository;

        public PedidoService(IPedidoRepository pedidoRepository)
        {
            _pedidoRepository = pedidoRepository;
        }

        public async Task<IEnumerable<PedidoDto>> GetAllAsync()
        {
            var pedidos = await _pedidoRepository.GetAllAsync();
            return pedidos.Select(p => new PedidoDto
            {
                Id = p.Id,
                NumeroPedido = p.NumeroPedido,
                Cliente = p.Cliente,
                Fecha = p.Fecha,
                Total = p.Total,
                Estado = p.Estado
            });
        }

        public async Task<PedidoDto?> GetByIdAsync(int id)
        {
            var p = await _pedidoRepository.GetByIdAsync(id);
            if (p == null) return null;
            return new PedidoDto
            {
                Id = p.Id,
                NumeroPedido = p.NumeroPedido,
                Cliente = p.Cliente,
                Fecha = p.Fecha,
                Total = p.Total,
                Estado = p.Estado
            };
        }

        public async Task<PedidoDto?> GetByNumeroPedidoAsync(string numeroPedido)
        {
            var p = await _pedidoRepository.GetByNumeroPedidoAsync(numeroPedido);
            if (p == null) return null;
            return new PedidoDto
            {
                Id = p.Id,
                NumeroPedido = p.NumeroPedido,
                Cliente = p.Cliente,
                Fecha = p.Fecha,
                Total = p.Total,
                Estado = p.Estado
            };
        }

        public async Task<PedidoDto> CreateAsync(CreatePedidoDto dto)
        {
            var pedido = new Pedido
            {
                NumeroPedido = dto.NumeroPedido,
                Cliente = dto.Cliente,
                Fecha = dto.Fecha,
                Total = dto.Total,
                Estado = dto.Estado
            };
            await _pedidoRepository.AddAsync(pedido);
            return new PedidoDto
            {
                Id = pedido.Id,
                NumeroPedido = pedido.NumeroPedido,
                Cliente = pedido.Cliente,
                Fecha = pedido.Fecha,
                Total = pedido.Total,
                Estado = pedido.Estado
            };
        }

        public async Task<bool> UpdateAsync(int id, UpdatePedidoDto dto)
        {
            var pedido = await _pedidoRepository.GetByIdAsync(id);
            if (pedido == null) return false;
            pedido.Cliente = dto.Cliente;
            pedido.Fecha = dto.Fecha;
            pedido.Total = dto.Total;
            pedido.Estado = dto.Estado;
            await _pedidoRepository.UpdateAsync(pedido);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var pedido = await _pedidoRepository.GetByIdAsync(id);
            if (pedido == null) return false;
            await _pedidoRepository.DeleteAsync(pedido);
            return true;
        }
    }
}