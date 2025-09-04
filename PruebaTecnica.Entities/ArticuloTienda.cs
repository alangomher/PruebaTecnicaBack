using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PruebaTecnica.Entities;

public partial class ArticuloTienda
{
    [Key]
    public int Id { get; set; }

    public int IdArticulo { get; set; }
    public int IdTienda { get; set; }
    public DateTime Fecha { get; set; }

    // Navegación
    [ForeignKey("IdArticulo")]
    public virtual Articulo Articulo { get; set; } = null!;

    [ForeignKey("IdTienda")]
    public virtual Tienda Tienda { get; set; } = null!;
}
