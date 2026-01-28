using GestionPedidos.Api.Application.DTOs;

namespace GestionPedidos.Api.Application.Interfaces
{
    public interface IPedidoService
    {
        Task<IEnumerable<PedidoDto>> GetAllAsync();
        Task<PedidoDto?> GetByIdAsync(int id);
        Task<PedidoDto?> GetByNumeroPedidoAsync(string numeroPedido);
        Task<PedidoDto> CreateAsync(CreatePedidoDto dto);
        Task<bool> UpdateAsync(int id, UpdatePedidoDto dto);
        Task<bool> DeleteAsync(int id);
    }
}