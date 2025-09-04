using PruebaTecnica.Entities;
using PruebaTecnica.Entities.DTOs.Articulo;
using PruebaTecnica.Entities.DTOs.Tienda;

namespace PruebaTecnica.Business.Interfaces
{
    public interface ITiendaService
    {
        Task<IEnumerable<TiendaDto>> GetAllAsync();
        Task<TiendaDto?> GetByIdAsync(int id);
        Task<Tienda> CreateAsync(Tienda tienda);
        Task<Tienda> UpdateAsync(UpdateTienda tienda);
        Task<bool> DeleteAsync(int id);
    }
}
