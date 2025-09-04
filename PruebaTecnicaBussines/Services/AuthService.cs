using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Business.Interfaces;
using PruebaTecnica.Data;
using PruebaTecnica.Entities;
using PruebaTecnica.Entities.DTOs;
using BCrypt.Net;

namespace PruebaTecnica.Business.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IJwtService _jwtService;

        public AuthService(AppDbContext context, IJwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        public async Task<LoginResponse?> LoginAsync(LoginRequest request)
        {
            var cliente = await GetClienteByEmailAsync(request.Email);

            if (cliente == null || !cliente.Activo)
                return null;

            if (!BCrypt.Net.BCrypt.Verify(request.Password, cliente.PasswordHash))
                return null;

            var token = _jwtService.GenerateToken(cliente);

            return new LoginResponse
            {
                Token = token,
                Cliente = cliente,
                Expiration = DateTime.UtcNow.AddHours(24)
            };
        }

        public async Task<LoginResponse> RegisterAsync(RegisterRequest request)
        {
            if (await EmailExistsAsync(request.Email))
            {
                throw new InvalidOperationException("El email ya está registrado");
            }

            var cliente = new Cliente
            {
                Nombre = request.Nombre,
                Apellido = request.Apellido,
                Direccion = request.Direccion,
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                FechaRegistro = DateTime.UtcNow,
                Activo = true
            };

            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();

            var token = _jwtService.GenerateToken(cliente);

            return new LoginResponse
            {
                Token = token,
                Cliente = cliente,
                Expiration = DateTime.UtcNow.AddHours(24)
            };
        }

        public async Task<Cliente?> GetClienteByEmailAsync(string email)
        {
            return await _context.Clientes
                .FirstOrDefaultAsync(c => c.Email.ToLower() == email.ToLower());
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Clientes
                .AnyAsync(c => c.Email.ToLower() == email.ToLower());
        }
    }
}
