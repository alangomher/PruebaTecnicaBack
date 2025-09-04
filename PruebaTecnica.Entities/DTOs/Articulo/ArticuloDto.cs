using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaTecnica.Entities.DTOs.Articulo
{
    public class ArticuloDto
    {
        public int IdArticulo { get; set; }
        public string? Codigo { get; set; }
        public string? Descripcion { get; set; }
        public decimal? Precio { get; set; }
        public string? Imagen { get; set; }
        public int Stock { get; set; }
        public List<TiendaDto>? Tiendas { get; set; }
    }

    public class TiendaDto
    {
        public int IdTienda { get; set; }
        public string? Sucursal { get; set; }
        public string? Direccion { get; set; }
    }
}
