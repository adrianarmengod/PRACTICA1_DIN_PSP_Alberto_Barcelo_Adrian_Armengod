using ServicioProcesamiento.Models;
using System.Windows;

namespace ServicioProcesamiento.Views
{
    public partial class DetalleWindow : Window
    {
        public DetalleWindow(PeticionRegistro peticion)
        {
            InitializeComponent();
            // La petición seleccionada es el DataContext de la ventana
            DataContext = peticion;
        }

        // Cierra la ventana
        private void Cerrar_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
