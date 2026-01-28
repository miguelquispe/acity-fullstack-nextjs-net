using GestionPedidos.Api.Application.DTOs;
using GestionPedidos.Api.Application.Interfaces;
using GestionPedidos.Api.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionPedidos.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PedidosController : ControllerBase
    {
        private readonly IPedidoService _pedidoService;
        private readonly ILogger<PedidosController> _logger;

        public PedidosController(IPedidoService pedidoService, ILogger<PedidosController> logger)
        {
            _pedidoService = pedidoService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<PedidoDto>>>> GetAll()
        {
            _logger.LogInformation("Obteniendo todos los pedidos");
            var result = await _pedidoService.GetAllAsync();
            return Ok(ApiResponse<IEnumerable<PedidoDto>>.CreateSuccess(result));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<PedidoDto>>> GetById(int id)
        {
            _logger.LogInformation("Obteniendo pedido con id {PedidoId}", id);
            var result = await _pedidoService.GetByIdAsync(id);
            if (result == null)
            {
                _logger.LogWarning("Pedido con id {PedidoId} no encontrado", id);
                return NotFound(ApiResponse<PedidoDto>.CreateError($"Pedido con id {id} no encontrado", status: 404));
            }
            return Ok(ApiResponse<PedidoDto>.CreateSuccess(result));
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<PedidoDto>>> Create([FromBody] CreatePedidoDto dto)
        {
            _logger.LogInformation("Creando nuevo pedido: {NumeroPedido}", dto.NumeroPedido);
            var created = await _pedidoService.CreateAsync(dto);
            _logger.LogInformation("Pedido creado con id {PedidoId}", created.Id);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, ApiResponse<PedidoDto>.CreateSuccess(created, 201));
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse>> Update(int id, [FromBody] UpdatePedidoDto dto)
        {
            _logger.LogInformation("Actualizando pedido con id {PedidoId}", id);
            var updated = await _pedidoService.UpdateAsync(id, dto);
            if (!updated)
            {
                _logger.LogWarning("No se encontró el pedido con id {PedidoId} para actualizar", id);
                return NotFound(ApiResponse.CreateError($"No se encontró el pedido con id {id} para actualizar", status: 404));
            }
            _logger.LogInformation("Pedido con id {PedidoId} actualizado", id);
            return Ok(ApiResponse.CreateSuccess(200));
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse>> Delete(int id)
        {
            _logger.LogInformation("Eliminando pedido con id {PedidoId}", id);
            var deleted = await _pedidoService.DeleteAsync(id);
            if (!deleted)
            {
                _logger.LogWarning("No se encontró el pedido con id {PedidoId} para eliminar", id);
                return NotFound(ApiResponse.CreateError($"No se encontró el pedido con id {id} para eliminar", status: 404));
            }
            _logger.LogInformation("Pedido con id {PedidoId} eliminado", id);
            return Ok(ApiResponse.CreateSuccess(200));
        }
    }
}
