using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PLZ.Models
{
    public class Recordatorio
    {
        [Key]
        [Column("RECORDATORIO_ID")]
        public int RecordatorioId { get; set; }

        [Column("USUARIO_ID")]
        public int UsuarioId { get; set; }

        [Column("TIPO_RECORDATORIO")]
        public string? TipoRecordatorio { get; set; }

        [Column("HORA_ENVIO")]
        public TimeSpan HoraEnvio { get; set; }

        [Column("DIAS_SEMANA")]
        public string? DiasSemana { get; set; }

        [Column("MENSAJE")]
        public string? Mensaje { get; set; }

        [Column("ACTIVO")]
        public bool Activo { get; set; }

        [Column("FECHA_CREACION")]
        public DateTime FechaCreacion { get; set; }
    }
}