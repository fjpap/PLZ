using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PLZ.Models
{
    public class Usuario
    {
        [Key]
        [Column("USUARIO_ID")]
        public int UsuarioId { get; set; }

        [Column("NOMBRE")]
        public string? Nombre { get; set; }

        [Column("APELLIDO")]
        public string? Apellido { get; set; }

        [Column("EMAIL")]
        public string? Email { get; set; }

        [Column("CONTRASENA")]
        public string? Contrasena { get; set; }

        [Column("FECHA_REGISTRO")]
        public DateTime FechaRegistro { get; set; }
    }
}