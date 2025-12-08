// Models/Pedido.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoriesSolution.Models
{
    [Table("pedido")]
    public class Pedido
    {
        [Key]
        [Column("ID_Pedido")]
        public int IdPedido { get; set; }

        [Required]
        [Column("ID_Pago")]
        public int IdPago { get; set; }

        [Required]
        [Column("ID_Codigo")]
        public int IdCodigo { get; set; }

        [Required]
        [StringLength(100)]
        public string Productos { get; set; } = null!;

        [Required]
        public int Cantidad { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }

        [Required]
        public double Valor_total { get; set; }

        [Required]
        [StringLength(255)]
        public string Descripcion { get; set; } = null!;

        [Column("id_cliente")]
        public long IdCliente { get; set; }

        // Relaciones
        [ForeignKey("IdPago")]
        public Pago Pago { get; set; } = null!;

        [ForeignKey("IdCodigo")]
        public Inventario Inventario { get; set; } = null!;
    }
}