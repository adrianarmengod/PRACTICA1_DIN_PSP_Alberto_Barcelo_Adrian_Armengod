using System.ComponentModel.DataAnnotations.Schema;

namespace GestionEscuela_Adrian_Alberto.Models
{
    // Clase de la tabla cursos (un curso tiene muchos alumnos, relación 1:N)
    [Table("cursos")]
    public class Curso
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public int? TutorId { get; set; }
    }
}
