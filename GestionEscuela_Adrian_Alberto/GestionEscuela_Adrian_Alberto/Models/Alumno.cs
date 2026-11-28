using System.ComponentModel.DataAnnotations.Schema;

namespace GestionEscuela_Adrian_Alberto.Models
{
    // Clase de la tabla alumnos
    [Table("alumnos")]
    public class Alumno
    {
        public int Id { get; set; }
        public string Dni { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string Apellidos { get; set; } = "";
        public DateTime FechaNacimiento { get; set; }
        public string? Email { get; set; }

        // Clave foránea al curso (puede ser null por el ON DELETE SET NULL)
        public int? CursoId { get; set; }
        // Curso del alumno, se carga con Include
        public Curso? Curso { get; set; }
    }
}
