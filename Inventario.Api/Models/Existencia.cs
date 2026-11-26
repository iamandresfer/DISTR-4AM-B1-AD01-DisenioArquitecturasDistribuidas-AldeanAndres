using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventario.Api.Models
{
    [Table("Existencia")]
    public class Existencia
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("IdExistencia")]
        public int IdExistencia { get; set; }

        [Range(1, int.MaxValue)]
        [Column("IdProducto")]
        public int IdProducto { get; set; }

        [Range(1, int.MaxValue)]
        [Column("IdBodega")]
        public int IdBodega { get; set; }

        [Range(0, int.MaxValue)]
        [Column("Stock")]
        public int Stock { get; set; }
    }
}
