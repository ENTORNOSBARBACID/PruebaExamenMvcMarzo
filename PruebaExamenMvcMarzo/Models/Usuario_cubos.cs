using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PruebaExamenMvcMarzo.Models
{
    [Table("USUARIOS_CUBOS")]
    public class Usuario_cubos
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        [Column("usuario")]
        public string Nombre { get; set; }
        [Column("contrasena")]
        public string Contraseña { get; set; }
    }
}
