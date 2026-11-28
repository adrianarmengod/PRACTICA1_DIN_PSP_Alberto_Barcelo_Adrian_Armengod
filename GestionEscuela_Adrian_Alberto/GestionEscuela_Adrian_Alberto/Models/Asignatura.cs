using System.ComponentModel.DataAnnotations.Schema;

namespace GestionEscuela_Adrian_Alberto.Models
{
    // Clase de la tabla asignaturas
    [Table("asignaturas")]
    public class Asignatura
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = "";
        public string Nombre { get; set; } = "";
        public int HorasSemanales { get; set; }
        public int? ProfesorId { get; set; }
    }
}
