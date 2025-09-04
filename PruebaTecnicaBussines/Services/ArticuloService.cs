using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Business.Interfaces;
using PruebaTecnica.Data;
using PruebaTecnica.Entities;
using PruebaTecnica.Entities.DTOs.Articulo;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PruebaTecnica.Business.Services
{
    public class ArticuloService : IArticuloService
    {
        private readonly AppDbContext _context;

        public ArticuloService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ArticuloDto>> GetAllAsync()
        {
            var articulos = await _context.Articulos
                .Include(a => a.ClienteArticulos)
                .Include(a => a.ArticuloTiendas)
                    .ThenInclude(at => at.Tienda)
                .ToListAsync();

            var articulosResult = new List<ArticuloDto>();

            foreach (var articulo in articulos)
            {
                var articuloDto = new ArticuloDto
                {
                    IdArticulo = articulo.IdArticulo,
                    Codigo = articulo.Codigo,
                    Descripcion = articulo.Descripcion,
                    Precio = articulo.Precio,
                    Imagen = articulo.Imagen,
                    Stock = articulo.Stock,


                    Tiendas = articulo.ArticuloTiendas?.Select(at => new TiendaDto
                    {
                        IdTienda = at.IdTienda,
                        Sucursal = at.Tienda?.Sucursal
                    }).ToList(),

                };

                articulosResult.Add(articuloDto);
            }

            return articulosResult;
        }

        public async Task<ArticuloDto?> GetByIdAsync(int id)
        {
            Articulo articulo = await _context.Articulos
                .Include(a => a.ClienteArticulos)
                .Include(a => a.ArticuloTiendas)
                .FirstOrDefaultAsync(a => a.IdArticulo == id);

            ArticuloDto result = new ArticuloDto()
            {
                IdArticulo = articulo!.IdArticulo,
                Codigo = articulo.Codigo,
                Descripcion = articulo.Descripcion,
                Precio = articulo.Precio,
                Stock = articulo.Stock,
                Tiendas = articulo.ArticuloTiendas?.Select(at => new TiendaDto
                {
                    IdTienda = at.IdTienda,
                    Sucursal = at.Tienda?.Sucursal,
                }).ToList(),
            };

            return result;
        }

        public async Task<Articulo?> GetByCodigoAsync(string codigo)
        {
            return await _context.Articulos
                .FirstOrDefaultAsync(a => a.Codigo == codigo);
        }

        public async Task<Articulo> CreateAsync(RegisterArticulo data)
        {
            var existeCodigo = await GetByCodigoAsync(data.Codigo);
            if (existeCodigo != null)
            {
                throw new InvalidOperationException($"Ya existe un artículo con el código {data.Codigo}");
            }
            Articulo articulo = new Articulo()
            {
                Codigo = data.Codigo,
                Descripcion = data.Descripcion,
                Precio = data.Precio,
                Imagen = data.Imagen,
                Stock = data.Stock,
            };
            _context.Articulos.Add(articulo);
            await _context.SaveChangesAsync();

            var id = await GetByCodigoAsync(data.Codigo);

            ArticuloTienda articuloTienda = new ArticuloTienda()
            {
                IdArticulo = id!.IdArticulo,
                IdTienda = data.IdTienda,
                Fecha = DateTime.UtcNow,
            };

            _context.ArticuloTiendas.Add(articuloTienda);
            await _context.SaveChangesAsync();

            return articulo;
        }

        public async Task<Articulo> UpdateAsync(UpdateArticulo data)
        {
            var articulo = await _context.Articulos
                .Include(a => a.ArticuloTiendas)
                .FirstOrDefaultAsync(a => a.IdArticulo == data.IdArticulo);

            if (articulo == null)
            {
                throw new ArgumentException($"Artículo con ID {data.IdArticulo} no encontrado");
            }

            articulo.Codigo = data.Codigo!;
            articulo.Descripcion = data.Descripcion;
            articulo.Precio = data.Precio;
            articulo.Imagen = data.Imagen;
            articulo.Stock = data.Stock;

            var articuloTiendaExistente = articulo.ArticuloTiendas
                .FirstOrDefault(at => at.IdTienda == data.Tienda);

            if (articuloTiendaExistente == null)
            {
                var relacionesExistentes = articulo.ArticuloTiendas.ToList();
                _context.ArticuloTiendas.RemoveRange(relacionesExistentes);

                var nuevaRelacion = new ArticuloTienda()
                {
                    IdArticulo = articulo.IdArticulo,
                    IdTienda = data.Tienda
                };
                _context.ArticuloTiendas.Add(nuevaRelacion);
            }
            else
            {
                var otrasRelaciones = articulo.ArticuloTiendas
                    .Where(at => at.IdTienda != data.Tienda)
                    .ToList();
                _context.ArticuloTiendas.RemoveRange(otrasRelaciones);
            }

            await _context.SaveChangesAsync();

            return articulo;
        }


        public async Task<bool> DeleteAsync(int id)
        {
            var articulo = await _context.Articulos.FindAsync(id);
            if (articulo == null) return false;

            _context.Articulos.Remove(articulo);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateStockAsync(int id, int nuevoStock)
        {
            var articulo = await _context.Articulos.FindAsync(id);
            if (articulo == null) return false;

            articulo.Stock = nuevoStock;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
