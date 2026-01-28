using GestionPedidos.Api.Application.DTOs;
using GestionPedidos.Api.Application.Interfaces;
using GestionPedidos.Api.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace GestionPedidos.Api.Controllers
{
    [ApiController]
    [Route("auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<ActionResult<ApiResponse<LoginResponse>>> Login([FromBody] LoginRequest request)
        {
            var result = await _authService.LoginAsync(request);
            if (result == null)
                return Unauthorized(ApiResponse<LoginResponse>.CreateError("Credenciales inválidas", status: 401));
            return Ok(ApiResponse<LoginResponse>.CreateSuccess(result));
        }
    }
}