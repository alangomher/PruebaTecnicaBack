using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PruebaTecnica.Entities;

public partial class Cliente
{
    [Key]
    public int IdCliente { get; set; }

    [Required]
    [MaxLength(500)]
    public string Nombre { get; set; } = null!;

    [Required]
    [MaxLength(500)]
    public string Apellido { get; set; } = null!;

    [MaxLength(500)]
    public string? Direccion { get; set; }
    [Required]
    [MaxLength(100)]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    public string PasswordHash { get; set; } = null!;

    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

    public bool Activo { get; set; } = true;
    public virtual ICollection<ClienteArticulo> ClienteArticulos { get; set; } = new List<ClienteArticulo>();

}
