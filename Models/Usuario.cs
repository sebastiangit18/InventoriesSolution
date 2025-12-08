// Models/Usuario.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoriesSolution.Models
{
    [Table("usuario")]
    public class Usuario
    {
        [Key]
        [Column("ID_usuario")]
        public int IdUsuario { get; set; }

        [Required]
        [Column("ID_rol")]
        public int IdRol { get; set; }

        [Required]
        [StringLength(50)]
        public string Nombre { get; set; } = null!;

        [Required]
        [EmailAddress]
        [StringLength(50)]
        public string Correo { get; set; } = null!;

        [Required]
        public long Telefono { get; set; }

        [Required]
        [StringLength(100)]
        public string Direccion { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string Contraseña { get; set; } = null!;

        public long? Cedula { get; set; }

        [StringLength(10)]
        public string? Genero { get; set; }

        public bool Activo { get; set; } = true;

        // Relaciones
        [ForeignKey("IdRol")]
        public Rol Rol { get; set; } = null!;

        public ICollection<Inventario> Inventarios { get; set; } = new List<Inventario>();
        public ICollection<Pago> Pagos { get; set; } = new List<Pago>();
    }
}