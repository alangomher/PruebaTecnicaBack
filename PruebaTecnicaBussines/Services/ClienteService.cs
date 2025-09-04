using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Business.Interfaces;
using PruebaTecnica.Data;
using PruebaTecnica.Entities;

namespace PruebaTecnica.Business.Services
{
    public class ClienteService : IClienteService
    {
        private readonly AppDbContext _context;

        public ClienteService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Cliente>> GetAllAsync()
        {
            return await _context.Clientes
                .Where(c => c.Activo)
                .Include(c => c.ClienteArticulos)
                .ThenInclude(ca => ca.Articulo)
                .ToListAsync();
        }

        public async Task<Cliente?> GetByIdAsync(int id)
        {
            return await _context.Clientes
                .Where(c => c.Activo)
                .Include(c => c.ClienteArticulos)
                .ThenInclude(ca => ca.Articulo)
                .FirstOrDefaultAsync(c => c.IdCliente == id);
        }

        public async Task<Cliente> CreateAsync(Cliente cliente)
        {
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
            return cliente;
        }

        public async Task<Cliente> UpdateAsync(Cliente cliente)
        {
            _context.Clientes.Update(cliente);
            await _context.SaveChangesAsync();
            return cliente;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return false;

            cliente.Activo = false;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}