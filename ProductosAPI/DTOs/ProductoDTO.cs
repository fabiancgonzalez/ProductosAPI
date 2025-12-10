namespace ProductosAPI.DTOs
{
    public class ProductoDTO
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public int? FamiliaProductoId { get; set; }
        public string? FamiliaProductoNombre { get; set; }
        public DateTime FechaCreacion { get; set; }
    }

    public class ProductoCreateDTO
    {
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public int? FamiliaProductoId { get; set; }
    }
}
