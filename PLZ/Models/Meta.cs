using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PLZ.Models
{
    public class Meta
    {
        [Key]
        [Column("META_ID")]
        public int MetaId { get; set; }

        [Column("USUARIO_ID")]
        public int UsuarioId { get; set; }

        [Column("TITULO")]
        [Required(ErrorMessage = "El título es obligatorio")]
        public string? Titulo { get; set; }

        [Column("DESCRIPCION")]
        public string? Descripcion { get; set; }

        [Column("META_VALOR")]
        [Required(ErrorMessage = "El valor meta es obligatorio")]
        public int MetaValor { get; set; }

        [Column("VALOR_ACTUAL")]
        public int ValorActual { get; set; }

        [Column("TIPO_META")]
        [Required(ErrorMessage = "El tipo de meta es obligatorio")]
        public string? TipoMeta { get; set; }

        [Column("FECHA_INICIO")]
        public DateTime FechaInicio { get; set; }

        [Column("FECHA_FIN")]
        public DateTime FechaFin { get; set; }

        [Column("COMPLETADA")]
        public bool Completada { get; set; }

        [NotMapped]
        public decimal Porcentaje { get; set; }
    }
}