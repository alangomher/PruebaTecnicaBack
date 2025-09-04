using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PruebaTecnica.Entities;

public partial class ClienteArticulo
{
    [Key]
    public int Id { get; set; }
    public int IdCliente { get; set; }
    public int IdArticulo { get; set; }
    public DateTime Fecha { get; set; }

    [ForeignKey("IdCliente")]
    public virtual Cliente Cliente { get; set; } = null!;

    [ForeignKey("IdArticulo")]
    public virtual Articulo Articulo { get; set; } = null!;
}
