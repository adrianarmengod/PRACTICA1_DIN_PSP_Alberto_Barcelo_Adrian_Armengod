using GestionEscuela_Adrian_Alberto.Models;
using System.IO;
using System.IO.Pipes;
using System.Text.Json;

namespace GestionEscuela_Adrian_Alberto
{
    public class Emisor
    {
        private readonly string _nombreTuberia;
        private NamedPipeClientStream? _pipeClient;
        private StreamReader? _reader;
        private StreamWriter? _writer;

        public string Error { get; set; } = "";

        public Emisor(string nombreTuberia)
        {
            _nombreTuberia = nombreTuberia;
        }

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

        private void ConectarAlServidor()
        {
            _pipeClient = new NamedPipeClientStream(".", _nombreTuberia, PipeDirection.InOut);
            _pipeClient.Connect(5000);

            _reader = new StreamReader(_pipeClient);
            _writer = new StreamWriter(_pipeClient) { AutoFlush = true };
        }

        private void EnviarDatos(Solicitud solicitud)
        {
            string jsonParaEnviar = JsonSerializer.Serialize(solicitud);
            _writer!.WriteLine(jsonParaEnviar);

            GuardarArchivo("solicitud_enviada.json", JsonSerializer.Serialize(solicitud, OpcionesArchivo()));
        }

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

        private JsonSerializerOptions OpcionesArchivo()
        {
            JsonSerializerOptions opciones = new JsonSerializerOptions
            {
                WriteIndented = true
            };
            return opciones;
        }

        private void GuardarArchivo(string nombreArchivo, string json)
        {
            string escritorio = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            File.WriteAllText(Path.Combine(escritorio, nombreArchivo), json);
        }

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
