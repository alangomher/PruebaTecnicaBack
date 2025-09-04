namespace PruebaTecnica.Entities.DTOs.Articulo
{
    public class UpdateArticulo
    {
        public int IdArticulo { get; set; }
        public string? Codigo { get; set; }
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
        public string? Imagen { get; set; }
        public int Stock { get; set; }
        public int Tienda { get; set; }
    }
}
