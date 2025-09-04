using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Business.Interfaces;
using PruebaTecnica.Data;
using PruebaTecnica.Entities;
using PruebaTecnica.Entities.DTOs.Articulo;
using PruebaTecnica.Entities.DTOs.Tienda;

namespace PruebaTecnica.Business.Services
{
    public class TiendaService : ITiendaService
    {
        private readonly AppDbContext _context;

        public TiendaService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TiendaDto>> GetAllAsync()
        {
            var tiendas = await _context.Tiendas
                .Include(t => t.ArticuloTiendas)
                .ThenInclude(at => at.Articulo)
                .ToListAsync();

            var tiendaResult = new List<TiendaDto>();

            foreach (var tienda in tiendas)
            {
                var tiendaDto = new TiendaDto
                {
                    IdTienda = tienda.IdTienda,
                    Sucursal = tienda.Sucursal,
                    Direccion = tienda.Direccion,
                };

                tiendaResult.Add(tiendaDto);
            }
            return tiendaResult;
        }

        public async Task<TiendaDto?> GetByIdAsync(int id)
        {
            Tienda tienda =  await _context.Tiendas
                .Include(t => t.ArticuloTiendas)
                .ThenInclude(at => at.Articulo)
                .FirstOrDefaultAsync(t => t.IdTienda == id);

            TiendaDto result = new TiendaDto()
            {
                IdTienda = tienda!.IdTienda,
                Sucursal = tienda.Sucursal,
                Direccion = tienda.Direccion,
                
            };

            return result;
        }

        public async Task<Tienda> CreateAsync(Tienda tienda)
        {
            _context.Tiendas.Add(tienda);
            await _context.SaveChangesAsync();
            return tienda;
        }

        public async Task<Tienda> UpdateAsync(UpdateTienda data)
        {
            var tienda = await _context.Tiendas.FirstOrDefaultAsync(x => x.IdTienda == data.IdTienda);

            tienda!.Sucursal = data.Sucursal!;
            tienda.Direccion = data.Direccion;

            await _context.SaveChangesAsync();
            return tienda;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var tienda = await _context.Tiendas.FindAsync(id);
            if (tienda == null) return false;

            _context.Tiendas.Remove(tienda);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}