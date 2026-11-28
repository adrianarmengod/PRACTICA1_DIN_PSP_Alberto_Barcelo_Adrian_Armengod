using System.ComponentModel.DataAnnotations.Schema;

namespace GestionEscuela_Adrian_Alberto.Models
{
    [Table("alumnos")]
    public class Alumno
    {
        public int Id { get; set; }
        public string Dni { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string Apellidos { get; set; } = "";
        public DateTime FechaNacimiento { get; set; }
        public string? Email { get; set; }

        public int? CursoId { get; set; }
        public Curso? Curso { get; set; }
    }
}
