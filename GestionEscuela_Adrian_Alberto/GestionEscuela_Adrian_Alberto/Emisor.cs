using GestionEscuela_Adrian_Alberto.Models;
using System.IO;
using System.IO.Pipes;
using System.Text.Json;

namespace GestionEscuela_Adrian_Alberto
{
    // Cliente de la tubería (Named Pipe): envía la solicitud a la aplicación 2 y recibe la respuesta
    public class Emisor
    {
        private readonly string _nombreTuberia;
        private NamedPipeClientStream? _pipeClient;
        private StreamReader? _reader;
        private StreamWriter? _writer;

        // Mensaje de error si algo falla
        public string Error { get; set; } = "";

        public Emisor(string nombreTuberia)
        {
            _nombreTuberia = nombreTuberia;
        }

        // Conecta, envía y recibe. Devuelve null si hay algún error
        public Respuesta? EnviarYRecibir(Solicitud solicitud)
        {
            Respuesta? respuesta = null;

            try
            {
                ConectarAlServidor();
                EnviarDatos(solicitud);
                respuesta = RecibirRespuesta();
            }
            catch (TimeoutException)
            {
                Error = "Tiempo de espera agotado. Asegúrate de que la aplicación 2 está abierta.";
            }
            catch (IOException ex)
            {
                Error = "Fallo en la comunicación: " + ex.Message;
            }
            catch (Exception ex)
            {
                Error = "Error: " + ex.Message;
            }
            finally
            {
                CerrarRecursos();
            }

            return respuesta;
        }

        // Se conecta a la tubería (espera como máximo 5 segundos)
        private void ConectarAlServidor()
        {
            _pipeClient = new NamedPipeClientStream(".", _nombreTuberia, PipeDirection.InOut);
            _pipeClient.Connect(5000);

            _reader = new StreamReader(_pipeClient);
            _writer = new StreamWriter(_pipeClient) { AutoFlush = true };
        }

        // Convierte la solicitud a JSON y la envía en una línea
        private void EnviarDatos(Solicitud solicitud)
        {
            string jsonParaEnviar = JsonSerializer.Serialize(solicitud);
            _writer!.WriteLine(jsonParaEnviar);

            GuardarArchivo("solicitud_enviada.json", JsonSerializer.Serialize(solicitud, OpcionesArchivo()));
        }

        // Lee la respuesta y la convierte de JSON a objeto
        private Respuesta RecibirRespuesta()
        {
            string? jsonRespuesta = _reader!.ReadLine();
            if (string.IsNullOrEmpty(jsonRespuesta))
            {
                throw new InvalidDataException("La aplicación 2 no devolvió datos.");
            }

            Respuesta? respuesta = JsonSerializer.Deserialize<Respuesta>(jsonRespuesta);
            if (respuesta == null)
            {
                throw new InvalidDataException("La respuesta de la aplicación 2 está vacía.");
            }

            GuardarArchivo("respuesta_recibida.json", JsonSerializer.Serialize(respuesta, OpcionesArchivo()));
            return respuesta;
        }

        // Opciones para que el JSON del archivo se lea mejor
        private JsonSerializerOptions OpcionesArchivo()
        {
            JsonSerializerOptions opciones = new JsonSerializerOptions
            {
                WriteIndented = true
            };
            return opciones;
        }

        // Guarda el JSON en un archivo del escritorio
        private void GuardarArchivo(string nombreArchivo, string json)
        {
            string escritorio = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            File.WriteAllText(Path.Combine(escritorio, nombreArchivo), json);
        }

        // Libera los recursos en orden inverso a su creación
        private void CerrarRecursos()
        {
            if (_writer != null)
                _writer.Dispose();

            if (_reader != null)
                _reader.Dispose();

            if (_pipeClient != null)
                _pipeClient.Dispose();
        }
    }
}
