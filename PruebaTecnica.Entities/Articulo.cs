using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PruebaTecnica.Entities;

public partial class Articulo
{
    [Key]
    public int IdArticulo { get; set; }

    [Required]
    [MaxLength(12)]
    public string Codigo { get; set; } = null!;

    [MaxLength(500)]
    public string? Descripcion { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Precio { get; set; }

    [MaxLength(255)]
    public string? Imagen { get; set; }

    public int Stock { get; set; }

    // Navegación
    public virtual ICollection<ClienteArticulo> ClienteArticulos { get; set; } = new List<ClienteArticulo>();
    public virtual ICollection<ArticuloTienda> ArticuloTiendas { get; set; } = new List<ArticuloTienda>();
}
