using System.Windows;

namespace ServicioProcesamiento
{
    public partial class DetalleWindow : Window
    {
        public DetalleWindow(PeticionRegistro peticion)
        {
            InitializeComponent();
            DataContext = peticion;
        }

        private void Cerrar_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
