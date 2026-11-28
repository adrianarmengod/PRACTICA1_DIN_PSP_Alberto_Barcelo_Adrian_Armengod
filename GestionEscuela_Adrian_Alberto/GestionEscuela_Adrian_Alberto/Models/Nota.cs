using System.ComponentModel.DataAnnotations.Schema;

namespace GestionEscuela_Adrian_Alberto.Models
{
    // Clase de la tabla notas: tabla intermedia entre alumnos y asignaturas (N:M)
    [Table("notas")]
    public class Nota
    {
        public int AlumnoId { get; set; }
        public int AsignaturaId { get; set; }
        public string Evaluacion { get; set; } = "";

        // Se llama Valor porque una propiedad no puede llamarse igual que su clase
        [Column("Nota")]
        public decimal Valor { get; set; }

        public Asignatura? Asignatura { get; set; }
    }
}
