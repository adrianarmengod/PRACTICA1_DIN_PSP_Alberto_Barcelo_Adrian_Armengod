using System.ComponentModel.DataAnnotations.Schema;

namespace GestionEscuela_Adrian_Alberto.Models
{
    [Table("notas")]
    public class Nota
    {
        public int AlumnoId { get; set; }
        public int AsignaturaId { get; set; }
        public string Evaluacion { get; set; } = "";

        [Column("Nota")]
        public decimal Valor { get; set; }

        public Asignatura? Asignatura { get; set; }
    }
}
