// Models/Rol.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoriesSolution.Models
{
    [Table("roles")]
    public class Rol
    {
        [Key]
        [Column("ID_rol")]
        public int IdRol { get; set; }

        [Required]
        [StringLength(50)]
        [Column("Nombre_rol")]
        public string NombreRol { get; set; } = null!;

        public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
    }
}