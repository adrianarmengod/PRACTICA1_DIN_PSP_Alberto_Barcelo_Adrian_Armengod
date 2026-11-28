using System.ComponentModel.DataAnnotations.Schema;

namespace GestionEscuela_Adrian_Alberto.Models
{
    // Clase de la tabla profesores
    [Table("profesores")]
    public class Profesor
    {
        public int Id { get; set; }
        public string Dni { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string Apellidos { get; set; } = "";
        public string? Email { get; set; }
        public string? Especialidad { get; set; }
    }
}
