using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TiendaCubosV2.Models
{
    [Table("Compra")]
    public class Compra
    {
        [Key]
        [Column("id_compra")]
        public int IdCompra { get; set; }
        [Column ("id_cubo")]
        public int IdCubo { get; set; }
        [Column ("Cantidad")]
        public int Cantidad { get; set; }
        [Column ("precio")]
        public int Precio { get; set; }
        [Column ("fechapedido")]
        public DateTime Fecha { get; set; }
    }
}
