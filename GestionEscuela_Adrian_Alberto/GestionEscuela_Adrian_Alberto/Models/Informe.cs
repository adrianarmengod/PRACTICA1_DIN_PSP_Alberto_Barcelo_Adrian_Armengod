using System.ComponentModel.DataAnnotations.Schema;

namespace GestionEscuela_Adrian_Alberto.Models
{
    // Clase de la tabla informes: guarda la nota media que devuelve la aplicación 2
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
