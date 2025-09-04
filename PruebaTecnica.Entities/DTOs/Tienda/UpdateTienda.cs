using System.ComponentModel.DataAnnotations;

namespace PruebaTecnica.Entities.DTOs.Tienda
{
    public class UpdateTienda
    {
        public int IdTienda { get; set; }
        public string? Sucursal { get; set; }
        public string? Direccion { get; set; }
    }
}
