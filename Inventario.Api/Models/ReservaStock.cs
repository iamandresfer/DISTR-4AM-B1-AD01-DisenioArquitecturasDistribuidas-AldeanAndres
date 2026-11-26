using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventario.Api.Models
{
    [Table("ReservaStock")]
    public class ReservaStock
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("IdReserva")]
        public int IdReserva { get; set; }

        [Range(1, int.MaxValue)]
        [Column("IdProducto")]
        public int IdProducto { get; set; }

        [Range(1, int.MaxValue)]
        [Column("IdBodega")]
        public int IdBodega { get; set; }

        [Range(1, int.MaxValue)]
        [Column("Cantidad")]
        public int Cantidad { get; set; }

        [Required]
        [StringLength(20)]
        [Column("Estado")]
        public string Estado { get; set; } = "RESERVADO";

        [Column("FechaCreacion", TypeName = "datetime")]
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}
