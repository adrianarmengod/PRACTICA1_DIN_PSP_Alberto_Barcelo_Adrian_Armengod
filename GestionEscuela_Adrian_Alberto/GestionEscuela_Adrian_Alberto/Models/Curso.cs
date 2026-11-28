using System.ComponentModel.DataAnnotations.Schema;

namespace GestionEscuela_Adrian_Alberto.Models
{
    [Table("cursos")]
    public class Curso
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public int? TutorId { get; set; }
    }
}
