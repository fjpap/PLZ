using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PLZ.Models
{
    public class Actividades
    {
        [Key]
        [Column("ACTIVIDADES_ID")]
        public int ActividadesId { get; set; }

        [Column("NOMBRE_ACTIVIDAD")]
        [Required(ErrorMessage = "La actividad es obligatoria")]
        public int NombreActividad { get; set; }

        [Column("TIPO_ACTIVIDAD")]
        [Required(ErrorMessage = "El tipo es obligatorio")]
        public int TipoActividad { get; set; }

        [Column("FECHA_ACTIVIDAD")]
        [Required(ErrorMessage = "La fecha es obligatoria")]
        public DateTime FechaActividad { get; set; }

        [Column("DURACION_MIN")]
        [Required(ErrorMessage = "La duración es obligatoria")]
        [Range(1, 1440, ErrorMessage = "La duración debe estar entre 1 y 1440 minutos")]
        public int DuracionMin { get; set; }

        [Column("USUARIO_ID")]
        public int UsuarioId { get; set; }

        
        [NotMapped]
        public string? ActividadNombre { get; set; }

        [NotMapped]
        public string? TipoNombre { get; set; }
    }
}