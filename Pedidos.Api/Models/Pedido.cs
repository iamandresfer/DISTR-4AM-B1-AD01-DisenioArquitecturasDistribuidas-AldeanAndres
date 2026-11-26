using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pedidos.Api.Models
{
    [Table("Pedido")]
    public class Pedido
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("IdPedido")]
        public int IdPedido { get; set; }

        [Range(1, int.MaxValue)]
        [Column("IdCliente")]
        public int IdCliente { get; set; }

        [Column("Fecha", TypeName = "datetime")]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Range(typeof(decimal), "0", "99999999.99")]
        [Column("Total", TypeName = "decimal(10,2)")]
        public decimal Total { get; set; }

        [Required]
        [StringLength(30)]
        [Column("Estado")]
        public string Estado { get; set; } = "PENDIENTE";
    }
}
