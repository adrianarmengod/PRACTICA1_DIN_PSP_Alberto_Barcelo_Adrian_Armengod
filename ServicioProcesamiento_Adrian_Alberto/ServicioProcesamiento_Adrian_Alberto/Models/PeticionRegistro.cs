namespace ServicioProcesamiento.Models
{
    public class PeticionRegistro
    {
        public string IdPeticion { get; set; } = "";
        public DateTime FechaRecepcion { get; set; }
        public string TipoOperacion { get; set; } = "";
        public string EstadoFinal { get; set; } = "";
        public string Detalle { get; set; } = "";
        public string ErrorTecnico { get; set; } = "";
        public string JsonRecibido { get; set; } = "";
        public string JsonEnviado { get; set; } = "";
    }
}
