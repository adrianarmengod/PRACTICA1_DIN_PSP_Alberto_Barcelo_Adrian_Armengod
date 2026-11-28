using System.Text.Json.Serialization;

namespace GestionEscuela_Adrian_Alberto.Models
{
    // Clases que se convierten a JSON para enviar y recibir por la tubería
    // Datos del alumno que se envían
    public class AlumnoSolicitud
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("nombre")]
        public string Nombre { get; set; } = "";

        [JsonPropertyName("apellidos")]
        public string Apellidos { get; set; } = "";
    }

    // Una nota que se envía
    public class NotaSolicitud
    {
        [JsonPropertyName("asignatura")]
        public string Asignatura { get; set; } = "";

        [JsonPropertyName("nota")]
        public decimal Nota { get; set; }
    }

    // Solicitud que la aplicación 1 envía a la aplicación 2
    public class Solicitud
    {
        [JsonPropertyName("idSolicitud")]
        public string IdSolicitud { get; set; } = "";

        [JsonPropertyName("operacion")]
        public string Operacion { get; set; } = "";

        [JsonPropertyName("alumno")]
        public AlumnoSolicitud Alumno { get; set; } = new AlumnoSolicitud();

        [JsonPropertyName("evaluacion")]
        public string Evaluacion { get; set; } = "";

        [JsonPropertyName("notas")]
        public List<NotaSolicitud> Notas { get; set; } = new List<NotaSolicitud>();
    }

    // Nota con su calificación (hereda de NotaSolicitud para no repetir datos)
    public class ResultadoNota : NotaSolicitud
    {
        [JsonPropertyName("clasificacion")]
        public string Clasificacion { get; set; } = "";
    }

    // Respuesta que devuelve la aplicación 2
    public class Respuesta
    {
        [JsonPropertyName("idSolicitud")]
        public string IdSolicitud { get; set; } = "";

        [JsonPropertyName("estado")]
        public string Estado { get; set; } = "";

        [JsonPropertyName("detalleError")]
        public string DetalleError { get; set; } = "";

        [JsonPropertyName("notaMedia")]
        public decimal NotaMedia { get; set; }

        [JsonPropertyName("clasificacion")]
        public string Clasificacion { get; set; } = "";

        [JsonPropertyName("resultados")]
        public List<ResultadoNota> Resultados { get; set; } = new List<ResultadoNota>();
    }
}
