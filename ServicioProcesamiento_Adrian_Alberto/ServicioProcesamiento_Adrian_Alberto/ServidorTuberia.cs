using System.IO;
using System.IO.Pipes;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace ServicioProcesamiento
{
    /// <summary>
    /// La App 2 es el SERVIDOR de la tubería. Funciona como Receptor.cs del ejemplo de clase,
    /// pero en un bucle (para atender muchas peticiones) y en un hilo secundario con async/await,
    /// para que la ventana no se quede congelada.
    /// </summary>
    public class ServidorTuberia
    {
        private readonly string nombreTuberia;

        // Método de la ventana que se llama cada vez que se procesa una petición
        private readonly Func<PeticionRegistro, Task> alProcesarPeticion;

        private readonly ProcesadorNotas procesador = new ProcesadorNotas();
        private CancellationTokenSource? cancelacion;

        private static readonly JsonSerializerOptions OpcionesLinea = new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public ServidorTuberia(string nombreTuberia, Func<PeticionRegistro, Task> alProcesarPeticion)
        {
            this.nombreTuberia = nombreTuberia;
            this.alProcesarPeticion = alProcesarPeticion;
        }

        /// <summary>
        /// Arranca el servidor en un hilo del ThreadPool (Task.Run) y vuelve enseguida.
        /// </summary>
        public void Iniciar()
        {
            cancelacion = new CancellationTokenSource();
            CancellationToken token = cancelacion.Token;
            Task.Run(() => BucleAsync(token));
        }

        public void Detener()
        {
            cancelacion?.Cancel();
        }

        /// <summary>
        /// Espera un cliente, lo atiende, y vuelve a esperar al siguiente.
        /// </summary>
        private async Task BucleAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    using NamedPipeServerStream pipe = new NamedPipeServerStream(nombreTuberia, PipeDirection.InOut,
                        1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous);

                    await pipe.WaitForConnectionAsync(token);
                    await AtenderClienteAsync(pipe);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (IOException)
                {
                    // El cliente se desconectó antes de tiempo: seguimos esperando al siguiente
                }
            }
        }

        /// <summary>
        /// Lee el JSON, lo procesa, envía la respuesta y avisa a la ventana.
        /// </summary>
        private async Task AtenderClienteAsync(NamedPipeServerStream pipe)
        {
            using StreamReader reader = new StreamReader(pipe);
            using StreamWriter writer = new StreamWriter(pipe) { AutoFlush = true };

            PeticionRegistro registro = new PeticionRegistro
            {
                IdPeticion = "(sin id)",
                TipoOperacion = "(desconocida)",
                FechaRecepcion = DateTime.Now
            };
            RespuestaProcesamiento respuesta;

            try
            {
                // 1. Recibir
                string? jsonRecibido = await reader.ReadLineAsync();
                if (string.IsNullOrEmpty(jsonRecibido))
                {
                    throw new InvalidDataException("Se recibió una cadena vacía.");
                }
                registro.JsonRecibido = jsonRecibido;

                // 2. Deserializar
                SolicitudProcesamiento? solicitud = JsonSerializer.Deserialize<SolicitudProcesamiento>(jsonRecibido);
                if (solicitud == null)
                {
                    throw new JsonException("El JSON recibido está vacío.");
                }
                registro.IdPeticion = solicitud.IdSolicitud;
                registro.TipoOperacion = solicitud.Operacion;

                // 3. Validar y procesar
                respuesta = procesador.Procesar(solicitud);
                registro.EstadoFinal = respuesta.Estado;
                registro.Detalle = respuesta.DetalleError ?? "";
            }
            catch (Exception ex)
            {
                // Cualquier excepción (JSON mal formado, etc.) se devuelve como error técnico
                registro.EstadoFinal = "Error técnico";
                registro.ErrorTecnico = ex.Message;
                respuesta = new RespuestaProcesamiento
                {
                    IdSolicitud = registro.IdPeticion,
                    Estado = "Error técnico",
                    DetalleError = ex.Message
                };
            }

            // 4. Enviar la respuesta serializada a la App 1
            string jsonRespuesta = JsonSerializer.Serialize(respuesta, OpcionesLinea);
            registro.JsonEnviado = jsonRespuesta;
            try
            {
                await writer.WriteLineAsync(jsonRespuesta);
                // Esperar a que el cliente lea todo antes de cerrar la tubería
                pipe.WaitForPipeDrain();
            }
            catch (IOException ex)
            {
                registro.ErrorTecnico = "No se pudo enviar la respuesta: " + ex.Message;
            }

            // 5. Avisar a la ventana para que muestre la petición
            await alProcesarPeticion(registro);
        }
    }
}
