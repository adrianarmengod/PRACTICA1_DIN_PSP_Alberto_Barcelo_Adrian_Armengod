using System.IO;
using System.IO.Pipes;

namespace ServicioProcesamiento
{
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

        public void EsperarCliente()
        {
            _pipeServer = new NamedPipeServerStream(_nombreTuberia, PipeDirection.InOut);
            _pipeServer.WaitForConnection();

            _reader = new StreamReader(_pipeServer);
            _writer = new StreamWriter(_pipeServer) { AutoFlush = true };
        }

        public string LeerDatos()
        {
            string? jsonRecibido = _reader!.ReadLine();

            if (string.IsNullOrEmpty(jsonRecibido))
            {
                throw new InvalidDataException("Cadena vacía.");
            }
            return jsonRecibido;
        }

        public void EnviarRespuesta(string jsonRespuesta)
        {
            _writer!.WriteLine(jsonRespuesta);
            _writer.Flush();
            _pipeServer!.WaitForPipeDrain();
        }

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
