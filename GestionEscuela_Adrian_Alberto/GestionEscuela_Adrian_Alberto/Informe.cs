using System.ComponentModel.DataAnnotations.Schema;

namespace GestionEscuela_Adrian_Alberto
{
    /// <summary>
    /// Informe que devuelve la App 2 (media de un alumno en una evaluación).
    /// Se guarda en la tabla informes.
    /// </summary>
    [Table("informes")]
    public class Informe
    {
        public int Id { get; set; }
        public string IdSolicitud { get; set; } = "";
        public int AlumnoId { get; set; }
        public string Evaluacion { get; set; } = "";
        public decimal NotaMedia { get; set; }
        public string Clasificacion { get; set; } = "";
        public string Estado { get; set; } = "";
        public DateTime Fecha { get; set; }
    }
}
