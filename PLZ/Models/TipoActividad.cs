using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PLZ.Models
{
    public class TipoActividad
    {
        [Key]
        [Column("TIPO_ID")]
        public int TipoId { get; set; }

        [Column("DESCRIPCION")]
        [Required(ErrorMessage = "La descripción es obligatoria")]
        public string? Descripcion { get; set; }
    }
}