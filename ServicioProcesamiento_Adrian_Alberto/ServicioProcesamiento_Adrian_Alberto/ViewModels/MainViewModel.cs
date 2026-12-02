using ServicioProcesamiento.Models;
using ServicioProcesamiento.Views;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;

namespace ServicioProcesamiento.ViewModels
{
    // ViewModel de la aplicación 2: recibe peticiones, las procesa y guarda el registro
    public class MainViewModel : ViewModelBase
    {
        // Archivo JSON del escritorio donde se guarda el registro
        private string rutaRegistro = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "registro_peticiones.json");

        // Peticiones que se muestran en el DataGrid
        public ObservableCollection<PeticionRegistro> Peticiones { get; set; } = new ObservableCollection<PeticionRegistro>();

        // Petición seleccionada en el DataGrid (SelectedItem)
        private PeticionRegistro? peticionSeleccionada;
        public PeticionRegistro? PeticionSeleccionada
        {
            get { return peticionSeleccionada; }
            set { peticionSeleccionada = value; OnPropertyChanged("PeticionSeleccionada"); }
        }

        // Texto de la barra de estado
        private string estado = "";
        public string Estado
        {
            get { return estado; }
            set { estado = value; OnPropertyChanged("Estado"); }
        }

        // Comandos del botón y del menú
        public ICommand VerDetalleCommand { get; }
        public ICommand AcercaDeCommand { get; }
        public ICommand SalirCommand { get; }

        // Constructor: carga el registro del JSON y arranca el servidor
        public MainViewModel()
        {
            VerDetalleCommand = new RelayCommand(_ => VerDetalle(), _ => PeticionSeleccionada != null);
            AcercaDeCommand = new RelayCommand(_ => AcercaDe());
            SalirCommand = new RelayCommand(_ => Application.Current.Shutdown());
            ///salir .close, quitar shutdown
      

            CargarRegistro();

            Estado = "Esperando peticiones en la tubería EscuelaTuberia...";
            // El servidor se ejecuta en un hilo del ThreadPool para no bloquear la ventana
            Task.Run(Escuchar);
        }


        // Bucle del servidor: espera un cliente, lo atiende y vuelve a esperar
        private async Task Escuchar()
        {
            while (true)
            {
                Receptor receptor = new Receptor("EscuelaTuberia");

                try
                {
                    // Se queda esperando hasta que se conecta la aplicación 1
                    receptor.EsperarCliente();
                }
                catch (Exception ex)
                {
                    receptor.CerrarRecursos();
                    // La interfaz solo se puede tocar desde su hilo, por eso usamos el Dispatcher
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
                    // Leemos el JSON, lo procesamos y enviamos la respuesta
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

                // La interfaz solo se puede tocar desde su hilo, por eso usamos el Dispatcher
                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    Peticiones.Add(registro);
                    GuardarRegistro();
                    Estado = "Última petición: " + registro.IdPeticion + " - " + registro.EstadoFinal;
                });
            }
        }


        // Deserializa el JSON (si no es válido es un error técnico)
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


        // Valida los datos y calcula la nota media
        private Respuesta Procesar(Solicitud solicitud)
        {
            Respuesta respuesta = new Respuesta();
            respuesta.IdSolicitud = solicitud.IdSolicitud;

            // Validaciones: si algún dato no es lógico es un error de validación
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

            // Media de las notas con LINQ
            decimal media = solicitud.Notas.Average(n => n.Nota);
            respuesta.NotaMedia = Math.Round(media, 2);
            respuesta.Clasificacion = Clasificar(respuesta.NotaMedia);
            respuesta.Estado = "Procesada correctamente";
            return respuesta;
        }

        // Marca la respuesta como error de validación
        private Respuesta ErrorValidacion(Respuesta respuesta, string detalle)
        {
            respuesta.Estado = "Error de validación";
            respuesta.DetalleError = detalle;
            return respuesta;
        }

        // Devuelve la calificación según la nota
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


        // Lee el registro del archivo JSON al abrir la aplicación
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

        // Guarda todas las peticiones en el archivo JSON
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


        // Abre la ventana con el detalle de la petición seleccionada
        private void VerDetalle()
        {
            if (PeticionSeleccionada == null)
            {
                return;
            }

            DetalleWindow ventana = new DetalleWindow(PeticionSeleccionada);
            ventana.ShowDialog();
        }

        // Abre la ventana Acerca de
        private void AcercaDe()
        {
            AcercaDeWindow ventana = new AcercaDeWindow();
            ventana.ShowDialog();
        }
    }
}
