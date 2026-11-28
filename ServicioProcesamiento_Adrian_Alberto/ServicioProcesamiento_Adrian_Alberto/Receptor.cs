using System.IO;
using System.IO.Pipes;

namespace ServicioProcesamiento
{
    // Servidor de la tubería (Named Pipe): recibe la solicitud de la aplicación 1 y responde
    public class Receptor
    {
        private readonly string _nombreTuberia;
        private NamedPipeServerStream? _pipeServer;
        private StreamReader? _reader;
        private StreamWriter? _writer;

        public Receptor(string nombreTuberia)
        {
            _nombreTuberia = nombreTuberia;
        }

        // Crea la tubería y espera a que se conecte un cliente
        public void EsperarCliente()
        {
            _pipeServer = new NamedPipeServerStream(_nombreTuberia, PipeDirection.InOut);
            _pipeServer.WaitForConnection();

            _reader = new StreamReader(_pipeServer);
            _writer = new StreamWriter(_pipeServer) { AutoFlush = true };
        }

        // Lee el JSON que envía el cliente
        public string LeerDatos()
        {
            string? jsonRecibido = _reader!.ReadLine();

            if (string.IsNullOrEmpty(jsonRecibido))
            {
                throw new InvalidDataException("Cadena vacía.");
            }
            return jsonRecibido;
        }

        // Envía la respuesta y espera a que el cliente la lea
        public void EnviarRespuesta(string jsonRespuesta)
        {
            _writer!.WriteLine(jsonRespuesta);
            _writer.Flush();
            _pipeServer!.WaitForPipeDrain();
        }

        // Libera los recursos en orden inverso a su creación
        public void CerrarRecursos()
        {
            if (_writer != null)
                _writer.Dispose();

            if (_reader != null)
                _reader.Dispose();

            if (_pipeServer != null)
                _pipeServer.Dispose();
        }
    }
}
