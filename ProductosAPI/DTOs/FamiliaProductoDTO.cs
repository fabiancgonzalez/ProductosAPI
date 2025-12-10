namespace ProductosAPI.DTOs
{
    public class FamiliaProductoDTO
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
    }

    public class FamiliaProductoCreateDTO
    {
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
    }
}
