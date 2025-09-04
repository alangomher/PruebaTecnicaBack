using PruebaTecnica.Entities;
using PruebaTecnica.Entities.DTOs;

namespace PruebaTecnica.Business.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse?> LoginAsync(LoginRequest request);
        Task<LoginResponse> RegisterAsync(RegisterRequest request);
        Task<Cliente?> GetClienteByEmailAsync(string email);
        Task<bool> EmailExistsAsync(string email);
    }
}
