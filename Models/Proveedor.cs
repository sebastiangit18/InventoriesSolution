// Models/Proveedor.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoriesSolution.Models
{
    [Table("proveedor")]
    public class Proveedor
    {
        [Key]
        [Column("id_proveedor")]
        public long IdProveedor { get; set; }

        [Required]
        [StringLength(50)]
        public string Nombre { get; set; } = null!;

        [Required]
        public string Nit { get; set; } = null!;

        [Required]
        public string Telefono { get; set; } = null!;

        [Required]
        public string Activo { get; set; } = "Si";

        [Column("ID_Pedido")]
        public int? IdPedido { get; set; }

        [Required]
        public string Correo { get; set; } = null!;

        [Required]
        [StringLength(200)]
        public string Direccion { get; set; } = null!;

        [ForeignKey("IdPedido")]
        public Pedido? Pedido { get; set; }
    }
}