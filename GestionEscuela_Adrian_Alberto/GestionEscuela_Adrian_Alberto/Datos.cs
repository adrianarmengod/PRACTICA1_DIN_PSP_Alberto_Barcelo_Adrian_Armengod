using System.Text.Json.Serialization;

namespace GestionEscuela_Adrian_Alberto
{
    // Estas clases son las del JSON que se ENVÍA a la App 2

    public class AlumnoSolicitud
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("nombre")]
        public string Nombre { get; set; } = "";

        [JsonPropertyName("apellidos")]
        public string Apellidos { get; set; } = "";
    }

    public class NotaSolicitud
    {
        [JsonPropertyName("asignatura")]
        public string Asignatura { get; set; } = "";

        [JsonPropertyName("nota")]
        public decimal Nota { get; set; }
    }

    public class SolicitudProcesamiento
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

    // Estas clases son las del JSON que se RECIBE de la App 2

    public class ResultadoNota
    {
        [JsonPropertyName("asignatura")]
        public string Asignatura { get; set; } = "";

        [JsonPropertyName("nota")]
        public decimal Nota { get; set; }

        [JsonPropertyName("clasificacion")]
        public string Clasificacion { get; set; } = "";
    }

    public class RespuestaProcesamiento
    {
        [JsonPropertyName("idSolicitud")]
        public string IdSolicitud { get; set; } = "";

        [JsonPropertyName("estado")]
        public string Estado { get; set; } = "";

        [JsonPropertyName("detalleError")]
        public string? DetalleError { get; set; }

        [JsonPropertyName("notaMedia")]
        public decimal NotaMedia { get; set; }

        [JsonPropertyName("clasificacion")]
        public string Clasificacion { get; set; } = "";

        [JsonPropertyName("resultados")]
        public List<ResultadoNota> Resultados { get; set; } = new List<ResultadoNota>();
    }
}
