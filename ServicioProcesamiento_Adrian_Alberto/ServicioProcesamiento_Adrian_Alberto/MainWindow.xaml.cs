using System.IO;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;

namespace ServicioProcesamiento
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(string propiedad)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propiedad));
        }

        // Nombre de la tubería: tiene que ser el mismo que usa la App 1
        private const string NombreTuberia = "EscuelaTuberia";

        // El registro se guarda junto al ejecutable
        private readonly string rutaRegistro = Path.Combine(AppContext.BaseDirectory, "registro_peticiones.json");

        private ServidorTuberia? servidor;

        public ObservableCollection<PeticionRegistro> Peticiones { get; set; }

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

        public MainWindow()
        {
            InitializeComponent();

            // Al abrir la app se cargan las peticiones guardadas en el JSON
            Peticiones = new ObservableCollection<PeticionRegistro>(RegistroJson.Cargar(rutaRegistro));
            DataContext = this;

            Loaded += MainWindow_Loaded;
            Closing += MainWindow_Closing;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Arrancamos el servidor de la tubería en segundo plano
            servidor = new ServidorTuberia(NombreTuberia, AlProcesarPeticion);
            servidor.Iniciar();
            Estado = "Escuchando en la tubería '" + NombreTuberia + "'...";
        }

        private void MainWindow_Closing(object? sender, CancelEventArgs e)
        {
            servidor?.Detener();
        }

        /// <summary>
        /// Este método se ejecuta en el hilo secundario del servidor.
        /// Como el DataGrid solo se puede tocar desde el hilo de la interfaz,
        /// usamos el Dispatcher para añadir la petición.
        /// </summary>
        private async Task AlProcesarPeticion(PeticionRegistro registro)
        {
            List<PeticionRegistro> copia = new List<PeticionRegistro>();

            await Dispatcher.InvokeAsync(() =>
            {
                Peticiones.Add(registro);
                copia = Peticiones.ToList();
                Estado = "Última petición: " + registro.IdPeticion + " (" + registro.EstadoFinal + ")";
            });

            // Guardamos todo el registro en el JSON
            await RegistroJson.GuardarAsync(rutaRegistro, copia);
        }

        private void VerDetalle_Click(object sender, RoutedEventArgs e)
        {
            if (PeticionSeleccionada == null)
            {
                Estado = "Selecciona una petición de la lista.";
                return;
            }

            DetalleWindow ventana = new DetalleWindow(PeticionSeleccionada);
            ventana.Owner = this;
            ventana.ShowDialog();
        }

        private void AcercaDe_Click(object sender, RoutedEventArgs e)
        {
            AcercaDeWindow ventana = new AcercaDeWindow();
            ventana.Owner = this;
            ventana.ShowDialog();
        }

        private void Salir_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
