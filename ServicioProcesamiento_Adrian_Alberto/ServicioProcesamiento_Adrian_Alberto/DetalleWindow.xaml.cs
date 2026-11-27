using System.Windows;

namespace ServicioProcesamiento
{
    public partial class DetalleWindow : Window
    {
        public DetalleWindow(PeticionRegistro peticion)
        {
            InitializeComponent();
            // La petición seleccionada es el DataContext y los TextBlock se enlazan a ella
            DataContext = peticion;
        }

        private void Cerrar_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
