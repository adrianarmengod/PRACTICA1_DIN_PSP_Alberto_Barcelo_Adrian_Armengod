using System.IO;
using System.IO.Pipes;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace GestionEscuela_Adrian_Alberto
{
    /// <summary>
    /// La App 1 es el CLIENTE de la tubería: se conecta a la App 2 (servidor),
    /// envía la solicitud en JSON y espera la respuesta en JSON.
    /// Es como Emisor.cs del ejemplo de clase, pero asíncrono para no bloquear la ventana.
    /// </summary>
    public class ClienteTuberia
    {
        private readonly string nombreTuberia;

        // Para que las tildes no salgan como \u00ED en el JSON
        private static readonly JsonSerializerOptions OpcionesLinea = new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        private static readonly JsonSerializerOptions OpcionesArchivo = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public ClienteTuberia(string nombreTuberia)
        {
            this.nombreTuberia = nombreTuberia;
        }

        /// <summary>
        /// Envía la solicitud y devuelve la respuesta de la App 2.
        /// Lanza TimeoutException si la App 2 no está abierta.
        /// </summary>
        public async Task<RespuestaProcesamiento> EnviarYRecibirAsync(SolicitudProcesamiento solicitud)
        {
            using NamedPipeClientStream pipe = new NamedPipeClientStream(".", nombreTuberia, PipeDirection.InOut);

            // Esperamos como máximo 5 segundos a que el servidor esté disponible
            await pipe.ConnectAsync(5000);

            using StreamReader reader = new StreamReader(pipe);
            using StreamWriter writer = new StreamWriter(pipe) { AutoFlush = true };

            // 1. Serializar y enviar (una sola línea)
            string jsonEnviar = JsonSerializer.Serialize(solicitud, OpcionesLinea);
            await writer.WriteLineAsync(jsonEnviar);
            GuardarArchivo("solicitud_enviada.json", solicitud);

            // 2. Recibir y deserializar
            string? jsonRespuesta = await reader.ReadLineAsync();
            if (string.IsNullOrEmpty(jsonRespuesta))
            {
                throw new InvalidDataException("La App 2 no devolvió datos.");
            }

            RespuestaProcesamiento? respuesta = JsonSerializer.Deserialize<RespuestaProcesamiento>(jsonRespuesta);
            if (respuesta == null)
            {
                throw new InvalidDataException("La respuesta de la App 2 no es válida.");
            }

            GuardarArchivo("respuesta_recibida.json", respuesta);
            return respuesta;
        }

        /// <summary>
        /// Guarda el JSON en la carpeta JSON junto al ejecutable (para entregarlo con el trabajo).
        /// </summary>
        private void GuardarArchivo<T>(string nombreArchivo, T objeto)
        {
            try
            {
                string carpeta = Path.Combine(AppContext.BaseDirectory, "JSON");
                Directory.CreateDirectory(carpeta);
                File.WriteAllText(Path.Combine(carpeta, nombreArchivo),
                    JsonSerializer.Serialize(objeto, OpcionesArchivo));
            }
            catch (Exception)
            {
                // Si no se puede guardar el archivo no es grave, la comunicación sigue funcionando
            }
        }
    }
}
