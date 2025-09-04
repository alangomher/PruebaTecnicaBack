using System.ComponentModel.DataAnnotations;

namespace PruebaTecnica.Entities.DTOs
{
    public class RegisterRequest
    {
        [Required]
        [MaxLength(500)]
        public string Nombre { get; set; } = null!;

        [Required]
        [MaxLength(500)]
        public string Apellido { get; set; } = null!;

        [MaxLength(500)]
        public string? Direccion { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = null!;
    }
}
