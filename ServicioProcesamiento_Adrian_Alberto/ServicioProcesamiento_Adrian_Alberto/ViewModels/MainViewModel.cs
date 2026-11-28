using ServicioProcesamiento.Models;
using ServicioProcesamiento.Views;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;

namespace ServicioProcesamiento.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private string rutaRegistro = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "registro_peticiones.json");

        public ObservableCollection<PeticionRegistro> Peticiones { get; set; } = new ObservableCollection<PeticionRegistro>();

        private PeticionRegistro? peticionSeleccionada;
        public PeticionRegistro? PeticionSeleccionada
        {
            get { return peticionSeleccionada; }
            set { peticionSeleccionada = value; OnPropertyChanged("PeticionSeleccionada"); }
        }

        private string estado = "";
        public string Estado
        {
            get { return estado; }
            set { estado = value; OnPropertyChanged("Estado"); }
        }

        public ICommand VerDetalleCommand { get; }
        public ICommand AcercaDeCommand { get; }
        public ICommand SalirCommand { get; }

        public MainViewModel()
        {
            VerDetalleCommand = new RelayCommand(_ => VerDetalle(), _ => PeticionSeleccionada != null);
            AcercaDeCommand = new RelayCommand(_ => AcercaDe());
            SalirCommand = new RelayCommand(_ => Application.Current.Shutdown());

            CargarRegistro();

            Estado = "Esperando peticiones en la tubería EscuelaTuberia...";
            Task.Run(Escuchar);
        }


        private async Task Escuchar()
        {
            while (true)
            {
                Receptor receptor = new Receptor("EscuelaTuberia");

                try
                {
                    receptor.EsperarCliente();
                }
                catch (Exception ex)
                {
                    receptor.CerrarRecursos();
                    await Application.Current.Dispatcher.InvokeAsync(() =>
                    {
                        Estado = "No se ha podido abrir la tubería: " + ex.Message;
                    });
                    return;
                }

                PeticionRegistro registro = new PeticionRegistro();
                registro.FechaRecepcion = DateTime.Now;

                try
                {
                    string jsonRecibido = receptor.LeerDatos();
                    registro.JsonRecibido = jsonRecibido;

                    Respuesta respuesta = ProcesarJson(jsonRecibido, registro);

                    string jsonRespuesta = JsonSerializer.Serialize(respuesta);
                    registro.JsonEnviado = jsonRespuesta;
                    receptor.EnviarRespuesta(jsonRespuesta);
                }
                catch (Exception ex)
                {
                    registro.EstadoFinal = "Error técnico";
                    registro.ErrorTecnico = ex.Message;
                }
                finally
                {
                    receptor.CerrarRecursos();
                }

                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    Peticiones.Add(registro);
                    GuardarRegistro();
                    Estado = "Última petición: " + registro.IdPeticion + " - " + registro.EstadoFinal;
                });
            }
        }


        private Respuesta ProcesarJson(string jsonRecibido, PeticionRegistro registro)
        {
            Respuesta respuesta = new Respuesta();

            try
            {
                Solicitud? solicitud = JsonSerializer.Deserialize<Solicitud>(jsonRecibido);
                if (solicitud == null)
                {
                    throw new InvalidDataException("El JSON recibido está vacío.");
                }

                registro.IdPeticion = solicitud.IdSolicitud;
                registro.TipoOperacion = solicitud.Operacion;

                respuesta = Procesar(solicitud);
            }
            catch (JsonException ex)
            {
                respuesta.Estado = "Error técnico";
                respuesta.DetalleError = "El JSON recibido no es válido.";
                registro.ErrorTecnico = ex.Message;
            }

            registro.EstadoFinal = respuesta.Estado;
            registro.Detalle = respuesta.DetalleError;
            return respuesta;
        }


        private Respuesta Procesar(Solicitud solicitud)
        {
            Respuesta respuesta = new Respuesta();
            respuesta.IdSolicitud = solicitud.IdSolicitud;

            if (solicitud.Operacion != "CalcularNotaMedia")
            {
                return ErrorValidacion(respuesta, "Campo operacion: operación no soportada.");
            }
            if (solicitud.Alumno.Id <= 0)
            {
                return ErrorValidacion(respuesta, "Campo alumno: el id del alumno no es válido.");
            }
            if (solicitud.Notas.Count == 0)
            {
                return ErrorValidacion(respuesta, "Campo notas: no hay notas para calcular la media.");
            }
            foreach (NotaSolicitud n in solicitud.Notas)
            {
                if (n.Nota < 0 || n.Nota > 10)
                {
                    return ErrorValidacion(respuesta, "Campo nota: la nota de " + n.Asignatura + " tiene que estar entre 0 y 10.");
                }
            }

            foreach (NotaSolicitud n in solicitud.Notas)
            {
                ResultadoNota resultado = new ResultadoNota();
                resultado.Asignatura = n.Asignatura;
                resultado.Nota = n.Nota;
                resultado.Clasificacion = Clasificar(n.Nota);
                respuesta.Resultados.Add(resultado);
            }

            decimal media = solicitud.Notas.Average(n => n.Nota);
            respuesta.NotaMedia = Math.Round(media, 2);
            respuesta.Clasificacion = Clasificar(respuesta.NotaMedia);
            respuesta.Estado = "Procesada correctamente";
            return respuesta;
        }

        private Respuesta ErrorValidacion(Respuesta respuesta, string detalle)
        {
            respuesta.Estado = "Error de validación";
            respuesta.DetalleError = detalle;
            return respuesta;
        }

        private string Clasificar(decimal nota)
        {
            if (nota < 5)
                return "Suspenso";
            if (nota < 7)
                return "Aprobado";
            if (nota < 9)
                return "Notable";
            return "Sobresaliente";
        }


        private void CargarRegistro()
        {
            try
            {
                if (File.Exists(rutaRegistro))
                {
                    string json = File.ReadAllText(rutaRegistro);
                    List<PeticionRegistro>? lista = JsonSerializer.Deserialize<List<PeticionRegistro>>(json);
                    if (lista != null)
                    {
                        foreach (PeticionRegistro p in lista)
                        {
                            Peticiones.Add(p);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Estado = "Error al leer el registro: " + ex.Message;
            }
        }

        private void GuardarRegistro()
        {
            try
            {
                JsonSerializerOptions opciones = new JsonSerializerOptions
                {
                    WriteIndented = true
                };
                string json = JsonSerializer.Serialize(Peticiones.ToList(), opciones);
                File.WriteAllText(rutaRegistro, json);
            }
            catch (Exception ex)
            {
                Estado = "Error al guardar el registro: " + ex.Message;
            }
        }


        private void VerDetalle()
        {
            if (PeticionSeleccionada == null)
            {
                return;
            }

            DetalleWindow ventana = new DetalleWindow(PeticionSeleccionada);
            ventana.ShowDialog();
        }

        private void AcercaDe()
        {
            AcercaDeWindow ventana = new AcercaDeWindow();
            ventana.ShowDialog();
        }
    }
}
