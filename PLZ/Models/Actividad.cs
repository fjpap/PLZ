using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PLZ.Models
{
    public class Actividad
    {
        [Key]
        [Column("ACTIVIDAD_ID")]
        public int ActividadId { get; set; }

        [Column("DESCRIPCION")]
        [Required(ErrorMessage = "La descripción es obligatoria")]
        public string? Descripcion { get; set; }
    }
}