using System.ComponentModel.DataAnnotations;

namespace ProductosAPI.Models
{
    public class FamiliaProducto
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(15)]
        public string Codigo { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        // Navegación
        public ICollection<Producto>? Productos { get; set; }
    }
}
