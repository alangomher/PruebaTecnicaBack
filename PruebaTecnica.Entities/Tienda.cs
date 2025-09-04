using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PruebaTecnica.Entities;

public partial class Tienda
{
    [Key]
    public int IdTienda { get; set; }

    [Required]
    [MaxLength(500)]
    public string Sucursal { get; set; } = null!;

    [MaxLength(500)]
    public string? Direccion { get; set; }

    // Navegación
    public virtual ICollection<ArticuloTienda> ArticuloTiendas { get; set; } = new List<ArticuloTienda>();
}
