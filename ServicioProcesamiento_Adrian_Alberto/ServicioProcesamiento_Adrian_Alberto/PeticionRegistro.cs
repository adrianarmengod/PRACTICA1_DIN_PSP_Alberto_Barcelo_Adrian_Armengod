namespace ServicioProcesamiento
{
    /// <summary>
    /// Una fila del registro de peticiones (DataGrid).
    /// Se guarda y se lee del archivo registro_peticiones.json.
    /// </summary>
    public class PeticionRegistro
    {
        public string IdPeticion { get; set; } = "";
        public DateTime FechaRecepcion { get; set; }
        public string TipoOperacion { get; set; } = "";

        // Estado final: "Procesada correctamente", "Error de validación" o "Error técnico"
        public string EstadoFinal { get; set; } = "";

        // Campo concreto que no cumple las reglas (solo en errores de validación)
        public string Detalle { get; set; } = "";

        // Mensaje de la excepción (solo en errores técnicos)
        public string ErrorTecnico { get; set; } = "";

        // JSON completo, para verlo en la ventana de detalle
        public string JsonRecibido { get; set; } = "";
        public string JsonEnviado { get; set; } = "";
    }
}
