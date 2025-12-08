
// Models/Inventario.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoriesSolution.Models
{
    [Table("inventario")]
    public class Inventario
    {
        [Key]
        [Column("ID_Codigo")]
        public int IdCodigo { get; set; }

        [Required]
        [Column("ID_usuario")]
        public int IdUsuario { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }

        [Required]
        public int Stock { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Precio { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre_producto { get; set; } = null!;

        [Required]
        [StringLength(50)]
        public string Marca_producto { get; set; } = null!;

        [Required]
        public int Cantidad { get; set; }

        public string? Descripcion { get; set; }

        [Column("fecha_actualizacion")]
        public DateTime? FechaActualizacion { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = null!;

        public bool Activo { get; set; } = true;

        // Relación
        [ForeignKey("IdUsuario")]
        public Usuario Usuario { get; set; } = null!;
    }
}