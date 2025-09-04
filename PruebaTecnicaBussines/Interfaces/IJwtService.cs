using PruebaTecnica.Entities;

namespace PruebaTecnica.Business.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(Cliente cliente);
        int? ValidateToken(string token);
    }
}
