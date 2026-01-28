using GestionPedidos.Api.Application.DTOs;

namespace GestionPedidos.Api.Application.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse?> LoginAsync(LoginRequest request);
    }
}