namespace ServicioProcesamiento.Models
{
    // Una fila del registro de peticiones (se guarda en registro_peticiones.json)
    public class PeticionRegistro
    {
        public string IdPeticion { get; set; } = "";
        public DateTime FechaRecepcion { get; set; }
        public string TipoOperacion { get; set; } = "";
        // Procesada correctamente, Error de validación o Error técnico
        public string EstadoFinal { get; set; } = "";
        // Campo que no cumple las reglas
        public string Detalle { get; set; } = "";
        // Mensaje de la excepción si la hubo
        public string ErrorTecnico { get; set; } = "";
        // JSON recibido y enviado, para verlos en el detalle
        public string JsonRecibido { get; set; } = "";
        public string JsonEnviado { get; set; } = "";
    }
}
