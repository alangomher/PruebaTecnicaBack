using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PruebaTecnica.Entities.DTOs.Articulo
{
    public class RegisterArticulo
    {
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
        public int IdTienda { get; set; }
    }
}
