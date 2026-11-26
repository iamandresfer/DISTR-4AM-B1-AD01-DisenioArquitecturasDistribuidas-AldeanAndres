using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Catalogo.Api.Models
{
    [Table("Producto")]
    public class Producto
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("IdProducto")]
        public int IdProducto { get; set; }

        [Range(1, int.MaxValue)]
        [Column("IdCategoria")]
        public int IdCategoria { get; set; }

        [Range(1, int.MaxValue)]
        [Column("IdMarca")]
        public int IdMarca { get; set; }

        [Required]
        [StringLength(150)]
        [Column("Nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Column("SKU")]
        public string SKU { get; set; } = string.Empty;

        [Range(typeof(decimal), "0", "99999999.99")]
        [Column("Precio", TypeName = "decimal(10,2)")]
        public decimal Precio { get; set; }

        [Column("Estado")]
        public bool Estado { get; set; } = true;
    }
}
