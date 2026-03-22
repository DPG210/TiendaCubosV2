using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TiendaCubosV2.Models
{
    [Table("CUBOS")]
    public class Cubo
    {
        [Key]
        [Column("ID_CUBO")]
        public int IdCubo { get; set; }
        [Column("Nombre")]
        public string Nombre { get; set; }
        [Column ("Modelo")]
        public string Modelo { get; set; }
        [Column("Marca")]
        public string Marca { get; set; }

        [Column("Imagen")]
        public string Imagen { get; set; }
        [Column("Precio")]
        public int Precio { get; set; }
    }
}
