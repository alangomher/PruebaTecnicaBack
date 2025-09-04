using PruebaTecnica.Entities;
using PruebaTecnica.Entities.DTOs.Articulo;

namespace PruebaTecnica.Business.Interfaces
{
    public interface IArticuloService
    {
        Task<IEnumerable<ArticuloDto>> GetAllAsync();
        Task<ArticuloDto?> GetByIdAsync(int id);
        Task<Articulo?> GetByCodigoAsync(string codigo);
        Task<Articulo> CreateAsync(RegisterArticulo articulo);
        Task<Articulo> UpdateAsync(UpdateArticulo articulo);
        Task<bool> DeleteAsync(int id);
        Task<bool> UpdateStockAsync(int id, int nuevoStock);
    }
}
