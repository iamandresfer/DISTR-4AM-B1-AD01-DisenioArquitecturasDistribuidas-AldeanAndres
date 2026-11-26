using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pedidos.Api.Models
{
    [Table("DetallePedido")]
    public class DetallePedido
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("IdDetalle")]
        public int IdDetalle { get; set; }

        [Range(1, int.MaxValue)]
        [Column("IdPedido")]
        public int IdPedido { get; set; }

        [Range(1, int.MaxValue)]
        [Column("IdProducto")]
        public int IdProducto { get; set; }

        [Range(1, int.MaxValue)]
        [Column("Cantidad")]
        public int Cantidad { get; set; }

        [Range(typeof(decimal), "0", "99999999.99")]
        [Column("PrecioUnitario", TypeName = "decimal(10,2)")]
        public decimal PrecioUnitario { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [Column("Subtotal", TypeName = "decimal(21,2)")]
        public decimal? Subtotal { get; set; }
    }
}
