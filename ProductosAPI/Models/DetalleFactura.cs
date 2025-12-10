using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductosAPI.Models
{
    public class DetalleFactura
    {
        public int Id { get; set; }

        public int FacturaId { get; set; }

        public int ProductoId { get; set; }

        [Required]
        [MaxLength(15)]
        public string CodigoProducto { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string NombreProducto { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Precio { get; set; }

        public int Cantidad { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Subtotal { get; set; }

        // Navegación
        [ForeignKey("FacturaId")]
        public Factura? Factura { get; set; }

        [ForeignKey("ProductoId")]
        public Producto? Producto { get; set; }
    }
}
