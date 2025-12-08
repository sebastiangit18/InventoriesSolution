// Models/Pago.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoriesSolution.Models
{
    [Table("pago")]
    public class Pago
    {
        [Key]
        [Column("ID_Pago")]
        public int IdPago { get; set; }

        [Required]
        [Column("ID_usuario")]
        public int IdUsuario { get; set; }

        [Required]
        [StringLength(50)]
        public string Lugar { get; set; } = null!;

        [Required]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }

        [Required]
        [StringLength(250)]
        public string Concepto { get; set; } = null!;

        [Column("valor_total")]
        public double? ValorTotal { get; set; }

        [Required]
        [StringLength(20)]
        public string Medio_de_pago { get; set; } = null!;

        [Required]
        public int Cuotas { get; set; }

        [Required]
        [Column("ID_Codigo")]
        public int IdCodigo { get; set; }

        // Relaciones
        [ForeignKey("IdUsuario")]
        public Usuario Usuario { get; set; } = null!;

        [ForeignKey("IdCodigo")]
        public Inventario Inventario { get; set; } = null!;

        public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
    }
}