namespace ProductosAPI.DTOs
{
    public class FacturaDTO
    {
        public int Id { get; set; }
        public string Numero { get; set; } = string.Empty;
        public string RUC { get; set; } = string.Empty;
        public string RazonSocial { get; set; } = string.Empty;
        public decimal Subtotal { get; set; }
        public decimal PorcentajeIGV { get; set; }
        public decimal IGV { get; set; }
        public decimal Total { get; set; }
        public DateTime FechaEmision { get; set; }
        public List<DetalleFacturaDTO> Detalles { get; set; } = new();
    }

    public class FacturaCreateDTO
    {
        public string RUC { get; set; } = string.Empty;
        public string RazonSocial { get; set; } = string.Empty;
        public decimal PorcentajeIGV { get; set; } = 18;
        public List<DetalleFacturaCreateDTO> Detalles { get; set; } = new();
    }

    public class DetalleFacturaDTO
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public string CodigoProducto { get; set; } = string.Empty;
        public string NombreProducto { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }
        public decimal Subtotal { get; set; }
    }

    public class DetalleFacturaCreateDTO
    {
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
    }
}
