using System.ComponentModel.DataAnnotations;

namespace ProductosAPI.Models
{
    public class Factura
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string Numero { get; set; } = string.Empty;

        [Required]
        [MaxLength(11)]
        public string RUC { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string RazonSocial { get; set; } = string.Empty;

        public decimal Subtotal { get; set; }

        public decimal PorcentajeIGV { get; set; } = 18; // 18% por defecto

        public decimal IGV { get; set; }

        public decimal Total { get; set; }

        public DateTime FechaEmision { get; set; } = DateTime.Now;

        // Navegación
        public ICollection<DetalleFactura>? Detalles { get; set; }
    }
}
