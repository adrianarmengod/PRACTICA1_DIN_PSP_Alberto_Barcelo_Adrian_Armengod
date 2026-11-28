using System.Windows;

namespace ServicioProcesamiento.Views
{
    public partial class AcercaDeWindow : Window
    {
        public AcercaDeWindow()
        {
            InitializeComponent();
        }

        // Cierra la ventana
        private void Cerrar_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
